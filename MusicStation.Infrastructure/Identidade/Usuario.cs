using Microsoft.AspNetCore.Identity;

namespace MusicStation.Infrastructure.Identidade;

public class Usuario : IdentityUser<Guid>
{
    public Usuario() => Id = Guid.NewGuid();

    public string NomeCompleto { get; set; } = string.Empty;
    public string? FotoPerfilUrl { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? UltimoAcesso { get; set; }
    public bool Ativo { get; set; } = true;
}
