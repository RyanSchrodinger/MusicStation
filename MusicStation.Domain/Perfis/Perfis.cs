namespace MusicStation.Domain.Perfis;

public enum StatusVerificacao { Pendente, Aprovado, Rejeitado }
public class Profissional
{
    public Guid UsuarioId { get; set; }
    public string NomeArtistico { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public StatusVerificacao Status { get; set; }
}
public class Empresa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ResponsavelId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public StatusVerificacao Status { get; set; }
}
public class Banda
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ResponsavelId { get; set; }
    public string Nome { get; set; } = string.Empty;
}
public class IntegranteBanda
{
    public Guid BandaId { get; set; }
    public Guid UsuarioId { get; set; }
    public bool Aceito { get; set; }
}
