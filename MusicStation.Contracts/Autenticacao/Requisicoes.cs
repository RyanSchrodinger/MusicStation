
using System.ComponentModel.DataAnnotations;

namespace MusicStation.Contracts.Autenticacao;

public sealed record CadastroRequisicao(
    [Required, StringLength(120)] string Nome,
    [Required, StringLength(30, MinimumLength = 3)] string NomeUsuario,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(128, MinimumLength = 12)] string Senha);

public sealed record LoginRequisicao(
    [Required, StringLength(256)] string Identificador,
    [Required, StringLength(128)] string Senha);

public sealed record ContaResposta(
    Guid Id,
    string Nome,
    string NomeUsuario,
    string Email,
    string[] Cargos);

public sealed record RenovarRequisicao(
    [Required, StringLength(128)] string RefreshToken);

public sealed record LoginResposta(
    string AccessToken,
    DateTime ExpiraEmUtc,
    ContaResposta Conta,
    string RefreshToken,
    DateTime RefreshExpiraEmUtc);
