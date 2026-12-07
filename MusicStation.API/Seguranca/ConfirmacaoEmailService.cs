using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using MusicStation.Infrastructure.Identidade;

namespace MusicStation.API.Seguranca;

public sealed class ConfirmacaoEmailService(UserManager<Usuario> usuarios, EmailService email, IDataProtectionProvider protecao)
{
    private const string Provedor = "MusicStation";
    private const string Nome = "ConfirmacaoEmailCodigo";
    private readonly IDataProtector protetor = protecao.CreateProtector("MusicStation.ConfirmacaoEmail.v1");
    private sealed record Desafio(string Codigo, string Email, string Selo, DateTimeOffset Expira, int Tentativas);

    private async Task<Desafio?> LerAsync(Usuario usuario)
    {
        var valor = await usuarios.GetAuthenticationTokenAsync(usuario, Provedor, Nome);
        if (valor is null) return null;
        try { return JsonSerializer.Deserialize<Desafio>(protetor.Unprotect(valor)); }
        catch (CryptographicException) { return null; }
        catch (JsonException) { return null; }
    }

    private Task<IdentityResult> SalvarAsync(Usuario usuario, Desafio desafio) =>
        usuarios.SetAuthenticationTokenAsync(usuario, Provedor, Nome, protetor.Protect(JsonSerializer.Serialize(desafio)));

    private static bool Corresponde(Usuario usuario, Desafio desafio) =>
        usuario.Email == desafio.Email && usuario.SecurityStamp == desafio.Selo;

    public async Task<bool> EnviarAsync(Usuario usuario)
    {
        if (!usuario.Ativo || usuario.EmailConfirmed || usuario.Email is null) return false;
        var agora = DateTimeOffset.UtcNow;
        var anterior = await LerAsync(usuario);
        if (anterior is not null && Corresponde(usuario, anterior) && anterior.Expira > agora.AddMinutes(9)) return false;
        var codigo = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6");
        var desafio = new Desafio(codigo, usuario.Email, usuario.SecurityStamp ?? "", agora.AddMinutes(10), 0);
        if (!(await SalvarAsync(usuario, desafio)).Succeeded) return false;
        await email.EnviarAsync(usuario.Email, "MusicStation - Confirmação de e-mail",
            $"Seu código de confirmação é: {codigo}\n\nVálido por 10 minutos. Não compartilhe este código.");
        return true;
    }

    public async Task<bool> ConfirmarAsync(Usuario usuario, string codigo)
    {
        var desafio = await LerAsync(usuario);
        if (!usuario.Ativo || usuario.EmailConfirmed || desafio is null || !Corresponde(usuario, desafio)
            || desafio.Expira <= DateTimeOffset.UtcNow || desafio.Tentativas >= 5) return false;
        if (!CryptographicOperations.FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(codigo), System.Text.Encoding.UTF8.GetBytes(desafio.Codigo)))
        {
            await SalvarAsync(usuario, desafio with { Tentativas = desafio.Tentativas + 1 });
            return false;
        }
        // Consumir antes de confirmar; uma falha de concorrência exige novo código.
        if (!(await usuarios.RemoveAuthenticationTokenAsync(usuario, Provedor, Nome)).Succeeded) return false;
        var tokenIdentity = await usuarios.GenerateEmailConfirmationTokenAsync(usuario);
        return (await usuarios.ConfirmEmailAsync(usuario, tokenIdentity)).Succeeded;
    }
}
