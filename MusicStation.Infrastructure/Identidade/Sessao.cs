namespace MusicStation.Infrastructure.Identidade;

public sealed class Sessao
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiraEmUtc { get; set; }
    public DateTime? RevogadaEmUtc { get; set; }
    public string SeloSeguranca { get; set; } = string.Empty;
}
