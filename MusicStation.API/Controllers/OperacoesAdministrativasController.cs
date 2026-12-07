using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStation.Domain.Perfis;
using MusicStation.Domain.Catalogo;
using MusicStation.Domain.Comercial;
using MusicStation.Domain.Seguranca;
using MusicStation.Infrastructure.Persistencia;

namespace MusicStation.API.Controllers;

[ApiController, Authorize, Route("api/administracao/operacoes")]
public sealed class OperacoesAdministrativasController(MusicStationDbContext db) : ControllerBase
{
    public sealed record Linha(Guid Id, string Nome, string Referencia, string Status, decimal Valor, int Quantidade);
    public sealed record Pagina(int Total, Linha[] Itens);
    private static bool Valida(int pagina, string? busca) => pagina is >= 1 and <= 10000 && (busca?.Length ?? 0) <= 120;
    [HttpGet("profissionais"), Authorize(Policy = PermissoesSistema.VerificarProfissionais)]
    public async Task<IActionResult> ProfissionalLista(int pagina = 1, string? busca = null, CancellationToken ct = default)
    {
        if (!Valida(pagina, busca)) return BadRequest();
        var consulta = db.Set<Profissional>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(x => x.UsuarioId.ToString().Contains(termo) || x.NomeArtistico.Contains(termo));
        }
        var total = await consulta.CountAsync(ct);
        var registros = await consulta.OrderBy(x => x.UsuarioId).Skip((pagina - 1) * 20).Take(20).ToArrayAsync(ct);
        return Ok(new Pagina(total, registros.Select(x => new Linha(x.UsuarioId, x.NomeArtistico, x.Descricao, x.Status.ToString(), 0m, 0)).ToArray()));
    }
    [HttpGet("empresas"), Authorize(Policy = PermissoesSistema.VerificarEmpresas)]
    public async Task<IActionResult> EmpresaLista(int pagina = 1, string? busca = null, CancellationToken ct = default)
    {
        if (!Valida(pagina, busca)) return BadRequest();
        var consulta = db.Set<Empresa>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(x => x.Id.ToString().Contains(termo) || x.Nome.Contains(termo));
        }
        var total = await consulta.CountAsync(ct);
        var registros = await consulta.OrderBy(x => x.Id).Skip((pagina - 1) * 20).Take(20).ToArrayAsync(ct);
        return Ok(new Pagina(total, registros.Select(x => new Linha(x.Id, x.Nome, x.ResponsavelId.ToString(), x.Status.ToString(), 0m, 0)).ToArray()));
    }
    [HttpGet("servicos"), Authorize(Policy = PermissoesSistema.ModerarConteudo)]
    public async Task<IActionResult> ServicoLista(int pagina = 1, string? busca = null, CancellationToken ct = default)
    {
        if (!Valida(pagina, busca)) return BadRequest();
        var consulta = db.Set<Servico>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(x => x.Id.ToString().Contains(termo) || x.Nome.Contains(termo));
        }
        var total = await consulta.CountAsync(ct);
        var registros = await consulta.OrderBy(x => x.Id).Skip((pagina - 1) * 20).Take(20).ToArrayAsync(ct);
        return Ok(new Pagina(total, registros.Select(x => new Linha(x.Id, x.Nome, x.ProfissionalId.ToString(), x.Ativo ? "Ativo" : "Inativo", x.Preco, 0)).ToArray()));
    }
    [HttpGet("instrumentos"), Authorize(Policy = PermissoesSistema.ModerarConteudo)]
    public async Task<IActionResult> InstrumentoLista(int pagina = 1, string? busca = null, CancellationToken ct = default)
    {
        if (!Valida(pagina, busca)) return BadRequest();
        var consulta = db.Set<Instrumento>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(x => x.Id.ToString().Contains(termo) || x.Nome.Contains(termo));
        }
        var total = await consulta.CountAsync(ct);
        var registros = await consulta.OrderBy(x => x.Id).Skip((pagina - 1) * 20).Take(20).ToArrayAsync(ct);
        return Ok(new Pagina(total, registros.Select(x => new Linha(x.Id, x.Nome, x.EmpresaId.ToString(), "Estoque", x.Preco, x.Estoque)).ToArray()));
    }
    [HttpGet("locacoes"), Authorize(Policy = PermissoesSistema.ConsultarFinanceiro)]
    public async Task<IActionResult> LocacaoLista(int pagina = 1, string? busca = null, CancellationToken ct = default)
    {
        if (!Valida(pagina, busca)) return BadRequest();
        var consulta = db.Set<Locacao>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(x => x.Id.ToString().Contains(termo));
        }
        var total = await consulta.CountAsync(ct);
        var registros = await consulta.OrderBy(x => x.Id).Skip((pagina - 1) * 20).Take(20).ToArrayAsync(ct);
        return Ok(new Pagina(total, registros.Select(x => new Linha(x.Id, "Locação", x.ClienteId.ToString(), x.Status.ToString(), x.Valor, x.Quantidade)).ToArray()));
    }
    [HttpGet("contratacoes"), Authorize(Policy = PermissoesSistema.ConsultarFinanceiro)]
    public async Task<IActionResult> ContratacaoLista(int pagina = 1, string? busca = null, CancellationToken ct = default)
    {
        if (!Valida(pagina, busca)) return BadRequest();
        var consulta = db.Set<Contratacao>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(x => x.Id.ToString().Contains(termo));
        }
        var total = await consulta.CountAsync(ct);
        var registros = await consulta.OrderBy(x => x.Id).Skip((pagina - 1) * 20).Take(20).ToArrayAsync(ct);
        return Ok(new Pagina(total, registros.Select(x => new Linha(x.Id, "Contratação", x.ClienteId.ToString(), x.Status.ToString(), x.Valor, 0)).ToArray()));
    }
    [HttpGet("pedidos"), Authorize(Policy = PermissoesSistema.ConsultarFinanceiro)]
    public async Task<IActionResult> PedidoLista(int pagina = 1, string? busca = null, CancellationToken ct = default)
    {
        if (!Valida(pagina, busca)) return BadRequest();
        var consulta = db.Set<Pedido>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(x => x.Id.ToString().Contains(termo));
        }
        var total = await consulta.CountAsync(ct);
        var registros = await consulta.OrderBy(x => x.Id).Skip((pagina - 1) * 20).Take(20).ToArrayAsync(ct);
        return Ok(new Pagina(total, registros.Select(x => new Linha(x.Id, "Pedido", x.ClienteId.ToString(), x.Status.ToString(), 0m, 0)).ToArray()));
    }
    [HttpGet("pagamentos"), Authorize(Policy = PermissoesSistema.ConsultarFinanceiro)]
    public async Task<IActionResult> PagamentoSimuladoLista(int pagina = 1, string? busca = null, CancellationToken ct = default)
    {
        if (!Valida(pagina, busca)) return BadRequest();
        var consulta = db.Set<PagamentoSimulado>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(x => x.Id.ToString().Contains(termo));
        }
        var total = await consulta.CountAsync(ct);
        var registros = await consulta.OrderBy(x => x.Id).Skip((pagina - 1) * 20).Take(20).ToArrayAsync(ct);
        return Ok(new Pagina(total, registros.Select(x => new Linha(x.Id, "Pagamento simulado", (x.PedidoId ?? x.LocacaoId ?? x.ContratacaoId).ToString()!, x.Aprovado ? "Aprovado" : "Recusado", x.Valor, 0)).ToArray()));
    }
}
