using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using MusicStation.Domain.Seguranca;

namespace MusicStation.Infrastructure.Identidade.Autorizacao;

public sealed class VerificadorPermissao(UserManager<Usuario> usuarios)
    : AuthorizationHandler<RequisitoPermissao>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, RequisitoPermissao requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true ||
            !PermissoesSistema.Todas.Contains(requirement.Permissao))
            return;

        var usuario = await usuarios.GetUserAsync(context.User);
        if (usuario is null || !usuario.Ativo || !usuario.EmailConfirmed ||
            await usuarios.IsLockedOutAsync(usuario))
            return;

        var cargos = await usuarios.GetRolesAsync(usuario);
        if (cargos.Contains(CargosSistema.SuperAdministrador))
        {
            context.Succeed(requirement);
            return;
        }

        if (!cargos.Any(c => CargosSistema.Todos.Contains(c)) ||
            PermissoesSistema.ExclusivaSuperAdministrador(requirement.Permissao))
            return;

        if (cargos.Any(c => PermissoesSistema.DoCargo(c).Contains(requirement.Permissao)))
        {
            context.Succeed(requirement);
            return;
        }

        var claims = await usuarios.GetClaimsAsync(usuario);
        if (claims.Any(c => c.Type == PermissoesSistema.TipoClaim &&
                            c.Value == requirement.Permissao))
            context.Succeed(requirement);
    }
}
