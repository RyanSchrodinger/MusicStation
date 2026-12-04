using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicStation.Domain.Seguranca;
using MusicStation.Infrastructure.Identidade;
using MusicStation.Infrastructure.Identidade.Autorizacao;
using MusicStation.Infrastructure.Persistencia;

internal static class InicializacaoBanco
{
    public static async Task ExecutarAsync(IServiceProvider servicos, IConfiguration configuracao)
    {
        var banco = servicos.GetRequiredService<MusicStationDbContext>();
        if (!await banco.Database.CanConnectAsync() ||
            (await banco.Database.GetPendingMigrationsAsync()).Any())
            throw new InvalidOperationException("Aplique as migrations antes da inicialização.");

        await servicos.GetRequiredService<InicializadorCargos>().InicializarAsync();
        var usuarios = servicos.GetRequiredService<UserManager<Usuario>>();
        if ((await usuarios.GetUsersInRoleAsync(CargosSistema.SuperAdministrador)).Count > 0)
        {
            Console.WriteLine("Superadministrador já existente. Nenhuma conta alterada.");
            return;
        }

        var nome = configuracao["SuperAdministrador:Nome"];
        var login = configuracao["SuperAdministrador:NomeUsuario"];
        var email = configuracao["SuperAdministrador:Email"];
        var senha = configuracao["SuperAdministrador:Senha"];
        if (new[] { nome, login, email, senha }.Any(string.IsNullOrWhiteSpace))
            throw new InvalidOperationException("Configure os quatro segredos do SuperAdministrador.");

        // Nunca promover uma conta existente com base apenas no e-mail ou login.
        if (await usuarios.FindByEmailAsync(email!) is not null ||
            await usuarios.FindByNameAsync(login!) is not null)
            throw new InvalidOperationException("Conta já existente. Inicialização interrompida.");

        var estrategia = banco.Database.CreateExecutionStrategy();
        await estrategia.ExecuteAsync(async () =>
        {
            await using var transacao = await banco.Database.BeginTransactionAsync();
            var usuario = new Usuario
            {
                NomeCompleto = nome!, UserName = login!, Email = email!,
                EmailConfirmed = true, Ativo = true, LockoutEnabled = true
            };
            Verificar(await usuarios.CreateAsync(usuario, senha!));
            Verificar(await usuarios.AddToRoleAsync(usuario, CargosSistema.SuperAdministrador));
            await transacao.CommitAsync();
        });
        Console.WriteLine("Superadministrador inicial criado.");
    }

    private static void Verificar(IdentityResult resultado)
    {
        if (!resultado.Succeeded)
            throw new InvalidOperationException(string.Join("; ", resultado.Errors.Select(e => e.Code)));
    }
}
