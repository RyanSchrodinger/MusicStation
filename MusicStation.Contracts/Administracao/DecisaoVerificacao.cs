using System.ComponentModel.DataAnnotations;
namespace MusicStation.Contracts.Administracao;
public record DecisaoVerificacao([Required] bool? Aprovar, [StringLength(1000)] string? Justificativa);
