using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;

namespace MusicStation.Infrastructure.Identidade;

public class ValidadorNomeUsuario : IUserValidator<Usuario>
{
    private static readonly HashSet<string> Reservados = new(StringComparer.OrdinalIgnoreCase)
        { "admin", "administrador", "suporte", "musicstation", "financeiro" };

    public Task<IdentityResult> ValidateAsync(UserManager<Usuario> manager, Usuario user)
    {
        var nome = user.UserName ?? string.Empty;
        if (!Regex.IsMatch(nome, @"\A[a-zA-Z0-9._]{3,30}\z") || Reservados.Contains(nome))
            return Task.FromResult(IdentityResult.Failed(new IdentityError
            {
                Code = "NomeUsuarioInvalido",
                Description = "Escolha um nome de usuário válido, não reservado, de 3 a 30 caracteres."
            }));
        return Task.FromResult(IdentityResult.Success);
    }
}
