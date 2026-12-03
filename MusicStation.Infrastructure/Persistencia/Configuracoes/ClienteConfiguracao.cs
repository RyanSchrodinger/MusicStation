using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicStation.Domain.Usuarios;
using MusicStation.Infrastructure.Identidade;

namespace MusicStation.Infrastructure.Persistencia.Configuracoes;

public class ClienteConfiguracao : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.HasKey(c => c.UsuarioId);
        builder.HasOne<Usuario>().WithOne().HasForeignKey<Cliente>(c => c.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
