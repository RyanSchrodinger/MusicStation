namespace MusicStation.Domain.Catalogo;

public class Categoria
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
}
public class Servico
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProfissionalId { get; set; }
    public Guid CategoriaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public bool Ativo { get; set; }
}
public class Instrumento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
}
public class ItemPortfolio
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProfissionalId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
}
