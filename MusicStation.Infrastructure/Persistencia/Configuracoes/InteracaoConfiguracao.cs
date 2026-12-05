using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicStation.Domain.Interacao;
using MusicStation.Domain.Comercial;
using MusicStation.Infrastructure.Identidade;

namespace MusicStation.Infrastructure.Persistencia.Configuracoes;

public sealed class InteracaoConfiguracao :
    IEntityTypeConfiguration<Conversa>,
    IEntityTypeConfiguration<Mensagem>,
    IEntityTypeConfiguration<Notificacao>,
    IEntityTypeConfiguration<Publicacao>,
    IEntityTypeConfiguration<Comentario>,
    IEntityTypeConfiguration<Curtida>,
    IEntityTypeConfiguration<Denuncia>,
    IEntityTypeConfiguration<Avaliacao>
{
    public void Configure(EntityTypeBuilder<Conversa> b)
    {
        b.ToTable("Conversas", t => t.HasCheckConstraint("CK_Conversas_Valido", "[Usuario1Id] <> [Usuario2Id]"));
        b.HasKey(x => x.Id);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.Usuario1Id).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.Usuario2Id).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.Usuario1Id, x.Usuario2Id }).IsUnique();
    }
    public void Configure(EntityTypeBuilder<Mensagem> b)
    {
        b.ToTable("Mensagens");
        b.HasKey(x => x.Id);
        b.HasOne<Conversa>().WithMany().HasForeignKey(x => x.ConversaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.RemetenteId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Conteudo).HasMaxLength(4000).IsRequired();
        b.HasIndex(x => new { x.ConversaId, x.CriadoEmUtc });
    }
    public void Configure(EntityTypeBuilder<Notificacao> b)
    {
        b.ToTable("Notificacoes");
        b.HasKey(x => x.Id);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Titulo).HasMaxLength(120).IsRequired();
        b.Property(x => x.Conteudo).HasMaxLength(4000).IsRequired();
        b.HasIndex(x => new { x.UsuarioId, x.LidaEmUtc });
    }
    public void Configure(EntityTypeBuilder<Publicacao> b)
    {
        b.ToTable("Publicacoes");
        b.HasKey(x => x.Id);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.AutorId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Conteudo).HasMaxLength(4000).IsRequired();
    }
    public void Configure(EntityTypeBuilder<Comentario> b)
    {
        b.ToTable("Comentarios");
        b.HasKey(x => x.Id);
        b.HasOne<Publicacao>().WithMany().HasForeignKey(x => x.PublicacaoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.AutorId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Conteudo).HasMaxLength(4000).IsRequired();
    }
    public void Configure(EntityTypeBuilder<Curtida> b)
    {
        b.ToTable("Curtidas");
        b.HasKey(x => x.Id);
        b.HasOne<Publicacao>().WithMany().HasForeignKey(x => x.PublicacaoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.PublicacaoId, x.UsuarioId }).IsUnique();
    }
    public void Configure(EntityTypeBuilder<Denuncia> b)
    {
        b.ToTable("Denuncias", t => t.HasCheckConstraint("CK_Denuncias_Valido", "(CASE WHEN [PublicacaoId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [ComentarioId] IS NULL THEN 0 ELSE 1 END) = 1"));
        b.HasKey(x => x.Id);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.AutorId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Publicacao>().WithMany().HasForeignKey(x => x.PublicacaoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Comentario>().WithMany().HasForeignKey(x => x.ComentarioId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Motivo).HasMaxLength(1000).IsRequired();
    }
    public void Configure(EntityTypeBuilder<Avaliacao> b)
    {
        b.ToTable("Avaliacoes", t => t.HasCheckConstraint("CK_Avaliacoes_Valido", "[Nota] BETWEEN 1 AND 5 AND (CASE WHEN [ContratacaoId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [PedidoId] IS NULL THEN 0 ELSE 1 END) = 1"));
        b.HasKey(x => x.Id);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.AutorId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Contratacao>().WithMany().HasForeignKey(x => x.ContratacaoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Pedido>().WithMany().HasForeignKey(x => x.PedidoId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Conteudo).HasMaxLength(4000).IsRequired();
        b.HasIndex(x => new { x.AutorId, x.ContratacaoId }).IsUnique().HasFilter("[ContratacaoId] IS NOT NULL");
        b.HasIndex(x => new { x.AutorId, x.PedidoId }).IsUnique().HasFilter("[PedidoId] IS NOT NULL");
    }
}
