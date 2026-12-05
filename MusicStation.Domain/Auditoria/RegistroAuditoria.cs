namespace MusicStation.Domain.Auditoria;

public sealed class RegistroAuditoria
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AdministradorId { get; set; }
    public Guid EntidadeId { get; set; }
    public string Entidade { get; set; } = "";
    public string Acao { get; set; } = "";
    public string Justificativa { get; set; } = "";
    public DateTime DataUtc { get; set; } = DateTime.UtcNow;
}
