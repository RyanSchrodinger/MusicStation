namespace MusicStation.Domain.Comercial;

public enum StatusSolicitacao { Pendente, Aceita, Recusada, Cancelada, Concluida }
public class Contratacao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClienteId { get; set; }
    public Guid ServicoId { get; set; }
    public DateTime InicioUtc { get; set; }
    public decimal Valor { get; set; }
    public StatusSolicitacao Status { get; set; }
}
public class Orcamento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ContratacaoId { get; set; }
    public decimal Valor { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateTime ValidadeUtc { get; set; }
    public StatusSolicitacao Status { get; set; }
}
public class Pedido
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClienteId { get; set; }
    public Guid EmpresaId { get; set; }
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public StatusSolicitacao Status { get; set; }
}
public class ItemPedido
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PedidoId { get; set; }
    public Guid InstrumentoId { get; set; }
    public int Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
}
public class Locacao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClienteId { get; set; }
    public Guid InstrumentoId { get; set; }
    public DateTime InicioUtc { get; set; }
    public DateTime FimUtc { get; set; }
    public int Quantidade { get; set; }
    public decimal Valor { get; set; }
    public StatusSolicitacao Status { get; set; }
}
public class PagamentoSimulado
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? PedidoId { get; set; }
    public Guid? ContratacaoId { get; set; }
    public Guid? LocacaoId { get; set; }
    public decimal Valor { get; set; }
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public bool Aprovado { get; set; }
}
