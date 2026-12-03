using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicStation.Infrastructure.Identidade;

namespace MusicStation.Infrastructure.Persistencia.Configuracoes;

public class UsuarioConfiguracao : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.Property(u => u.NomeCompleto).HasMaxLength(120).IsRequired();
        builder.Property(u => u.UserName).HasMaxLength(30).IsRequired();
        builder.Property(u => u.NormalizedUserName).HasMaxLength(30).IsRequired();
        builder.Property(u => u.Email).IsRequired();
        builder.Property(u => u.NormalizedEmail).IsRequired();
        builder.HasIndex(u => u.NormalizedEmail).IsUnique();
        builder.Property(u => u.FotoPerfilUrl).HasMaxLength(2048);
    }
}
