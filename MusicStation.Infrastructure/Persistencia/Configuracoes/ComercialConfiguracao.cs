using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicStation.Domain.Comercial;
using MusicStation.Domain.Catalogo;
using MusicStation.Domain.Perfis;
using MusicStation.Domain.Usuarios;

namespace MusicStation.Infrastructure.Persistencia.Configuracoes;

public sealed class ComercialConfiguracao : IEntityTypeConfiguration<Contratacao>,
    IEntityTypeConfiguration<Orcamento>,
    IEntityTypeConfiguration<Pedido>,
    IEntityTypeConfiguration<ItemPedido>,
    IEntityTypeConfiguration<Locacao>,
    IEntityTypeConfiguration<PagamentoSimulado>
{
    public void Configure(EntityTypeBuilder<Contratacao> b)
    {
        b.ToTable("Contratacoes", t => t.HasCheckConstraint("CK_Contratacoes_Valores", "[Valor] >= 0"));
        b.HasKey(x => x.Id);
        b.HasOne<Cliente>().WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Servico>().WithMany().HasForeignKey(x => x.ServicoId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Valor).HasPrecision(18, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
    }
    public void Configure(EntityTypeBuilder<Orcamento> b)
    {
        b.ToTable("Orcamentos", t => t.HasCheckConstraint("CK_Orcamentos_Valores", "[Valor] >= 0"));
        b.HasKey(x => x.Id);
        b.HasOne<Contratacao>().WithMany().HasForeignKey(x => x.ContratacaoId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Valor).HasPrecision(18, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Descricao).HasMaxLength(2000).IsRequired();
    }
    public void Configure(EntityTypeBuilder<Pedido> b)
    {
        b.ToTable("Pedidos");
        b.HasKey(x => x.Id);
        b.HasOne<Cliente>().WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Empresa>().WithMany().HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
    }
    public void Configure(EntityTypeBuilder<ItemPedido> b)
    {
        b.ToTable("ItensPedido", t => t.HasCheckConstraint("CK_ItensPedido_Valores", "[Quantidade] > 0 AND [ValorUnitario] >= 0"));
        b.HasKey(x => x.Id);
        b.HasOne<Pedido>().WithMany().HasForeignKey(x => x.PedidoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Instrumento>().WithMany().HasForeignKey(x => x.InstrumentoId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.ValorUnitario).HasPrecision(18, 2);
    }
    public void Configure(EntityTypeBuilder<Locacao> b)
    {
        b.ToTable("Locacoes", t => t.HasCheckConstraint("CK_Locacoes_Valores", "[Quantidade] > 0 AND [Valor] >= 0 AND [FimUtc] > [InicioUtc]"));
        b.HasKey(x => x.Id);
        b.HasOne<Cliente>().WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Instrumento>().WithMany().HasForeignKey(x => x.InstrumentoId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Valor).HasPrecision(18, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
    }
    public void Configure(EntityTypeBuilder<PagamentoSimulado> b)
    {
        b.ToTable("PagamentosSimulados", t => t.HasCheckConstraint("CK_PagamentosSimulados_Valores", "[Valor] >= 0 AND (CASE WHEN [PedidoId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [ContratacaoId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [LocacaoId] IS NULL THEN 0 ELSE 1 END) = 1"));
        b.HasKey(x => x.Id);
        b.HasOne<Pedido>().WithMany().HasForeignKey(x => x.PedidoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Contratacao>().WithMany().HasForeignKey(x => x.ContratacaoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Locacao>().WithMany().HasForeignKey(x => x.LocacaoId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Valor).HasPrecision(18, 2);
    }
}
