using System.ComponentModel.DataAnnotations;

namespace MusicStation.Contracts.Autenticacao;

public sealed record CadastroRequisicao(
    [property: Required, StringLength(120)] string Nome,
    [property: Required, StringLength(30, MinimumLength = 3)] string NomeUsuario,
    [property: Required, EmailAddress, StringLength(256)] string Email,
    [property: Required, StringLength(128, MinimumLength = 12)] string Senha);

public sealed record LoginRequisicao(
    [property: Required, StringLength(256)] string Identificador,
    [property: Required, StringLength(128)] string Senha);

public sealed record ContaResposta(Guid Id, string Nome, string NomeUsuario, string Email, string[] Cargos);
public sealed record RenovarRequisicao([property: Required, StringLength(128)] string RefreshToken);
public sealed record LoginResposta(string AccessToken, DateTime ExpiraEmUtc, ContaResposta Conta,
    string RefreshToken, DateTime RefreshExpiraEmUtc);
