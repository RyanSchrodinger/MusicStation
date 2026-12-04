using System.ComponentModel.DataAnnotations;
namespace MusicStation.Contracts.Catalogo;
public record NomeRequisicao([Required, StringLength(120)] string Nome);
public record ProfissionalRequisicao([Required, StringLength(120)] string NomeArtistico, [StringLength(2000)] string Descricao);
public record ServicoRequisicao([Required, StringLength(120)] string Nome, Guid CategoriaId, [Range(typeof(decimal), "0", "9999999999999999.99")] decimal Preco, bool Ativo);
public record InstrumentoRequisicao([Required, StringLength(120)] string Nome, [Range(typeof(decimal), "0", "9999999999999999.99")] decimal Preco, [Range(0,int.MaxValue)] int Estoque);
public record PortfolioRequisicao([Required, StringLength(2048)] string Url, [Required, RegularExpression("^(foto|video)$")] string Tipo);
