using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicStation.Domain.Auditoria;
using MusicStation.Infrastructure.Identidade;

namespace MusicStation.Infrastructure.Persistencia.Configuracoes;

public sealed class RegistroAuditoriaConfiguracao : IEntityTypeConfiguration<RegistroAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAuditoria> b)
    {
        b.ToTable("RegistrosAuditoria");
        b.HasKey(x => x.Id);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.AdministradorId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Entidade).HasMaxLength(40).IsRequired();
        b.Property(x => x.Acao).HasMaxLength(40).IsRequired();
        b.Property(x => x.Justificativa).HasMaxLength(1000).IsRequired();
        b.HasIndex(x => x.DataUtc);
        b.HasIndex(x => new { x.Entidade, x.EntidadeId });
    }
}
