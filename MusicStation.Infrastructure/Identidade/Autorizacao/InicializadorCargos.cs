using Microsoft.AspNetCore.Identity;
using MusicStation.Domain.Seguranca;

namespace MusicStation.Infrastructure.Identidade.Autorizacao;

public sealed class InicializadorCargos(RoleManager<IdentityRole<Guid>> cargos)
{
    public async Task InicializarAsync()
    {
        foreach (var nome in CargosSistema.Todos)
        {
            if (await cargos.RoleExistsAsync(nome))
                continue;

            var resultado = await cargos.CreateAsync(new IdentityRole<Guid>(nome)
            {
                Id = Guid.NewGuid()
            });
            if (!resultado.Succeeded && !await cargos.RoleExistsAsync(nome))
                throw new InvalidOperationException($"Falha ao criar cargo {nome}: " +
                    string.Join("; ", resultado.Errors.Select(e => e.Code)));
        }
    }
}
