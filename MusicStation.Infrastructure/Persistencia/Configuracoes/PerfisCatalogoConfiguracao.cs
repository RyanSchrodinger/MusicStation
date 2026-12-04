using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicStation.Domain.Perfis;
using MusicStation.Domain.Catalogo;
using MusicStation.Infrastructure.Identidade;

namespace MusicStation.Infrastructure.Persistencia.Configuracoes;

public sealed class PerfisCatalogoConfiguracao :
    IEntityTypeConfiguration<Profissional>, IEntityTypeConfiguration<Empresa>,
    IEntityTypeConfiguration<Banda>, IEntityTypeConfiguration<IntegranteBanda>,
    IEntityTypeConfiguration<Categoria>, IEntityTypeConfiguration<Servico>,
    IEntityTypeConfiguration<Instrumento>, IEntityTypeConfiguration<ItemPortfolio>
{
    public void Configure(EntityTypeBuilder<Profissional> b)
    {
        b.ToTable("Profissionais"); b.HasKey(x => x.UsuarioId);
        b.HasOne<Usuario>().WithOne().HasForeignKey<Profissional>(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.NomeArtistico).HasMaxLength(120).IsRequired();
        b.Property(x => x.Descricao).HasMaxLength(2000);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
    }
    public void Configure(EntityTypeBuilder<Empresa> b)
    {
        b.ToTable("Empresas"); b.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.ResponsavelId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
    }
    public void Configure(EntityTypeBuilder<Banda> b)
    {
        b.ToTable("Bandas"); b.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.ResponsavelId).OnDelete(DeleteBehavior.Restrict);
    }
    public void Configure(EntityTypeBuilder<IntegranteBanda> b)
    {
        b.ToTable("IntegrantesBanda"); b.HasKey(x => new { x.BandaId, x.UsuarioId });
        b.HasOne<Banda>().WithMany().HasForeignKey(x => x.BandaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
    }
    public void Configure(EntityTypeBuilder<Categoria> b)
    {
        b.ToTable("Categorias"); b.Property(x => x.Nome).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Nome).IsUnique();
    }
    public void Configure(EntityTypeBuilder<Servico> b)
    {
        b.ToTable("Servicos", t => t.HasCheckConstraint("CK_Servicos_Preco", "[Preco] >= 0"));
        b.Property(x => x.Nome).HasMaxLength(120).IsRequired(); b.Property(x => x.Preco).HasPrecision(18,2);
        b.HasOne<Profissional>().WithMany().HasForeignKey(x => x.ProfissionalId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Categoria>().WithMany().HasForeignKey(x => x.CategoriaId).OnDelete(DeleteBehavior.Restrict);
    }
    public void Configure(EntityTypeBuilder<Instrumento> b)
    {
        b.ToTable("Instrumentos", t => t.HasCheckConstraint("CK_Instrumentos_Valores", "[Preco] >= 0 AND [Estoque] >= 0"));
        b.Property(x => x.Nome).HasMaxLength(120).IsRequired(); b.Property(x => x.Preco).HasPrecision(18,2);
        b.HasOne<Empresa>().WithMany().HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
    }
    public void Configure(EntityTypeBuilder<ItemPortfolio> b)
    {
        b.ToTable("ItensPortfolio"); b.Property(x => x.Url).HasMaxLength(2048).IsRequired();
        b.Property(x => x.Tipo).HasMaxLength(20).IsRequired();
        b.HasOne<Profissional>().WithMany().HasForeignKey(x => x.ProfissionalId).OnDelete(DeleteBehavior.Restrict);
    }
}
