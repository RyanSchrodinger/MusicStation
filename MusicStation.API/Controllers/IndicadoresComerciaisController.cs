using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStation.Domain.Comercial;
using MusicStation.Domain.Seguranca;
using MusicStation.Infrastructure.Persistencia;

namespace MusicStation.API.Controllers;

[ApiController, Authorize(Policy = PermissoesSistema.ConsultarFinanceiro)]
[Route("api/administracao/indicadores-comerciais")]
public sealed class IndicadoresComerciaisController(MusicStationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Consultar(CancellationToken ct)
    {
        var pagamentos = db.Set<PagamentoSimulado>().AsNoTracking();
        var locacoes = db.Set<Locacao>().AsNoTracking();
        var contratacoes = db.Set<Contratacao>().AsNoTracking();
        var pedidos = db.Set<Pedido>().AsNoTracking();
        return Ok(new {
            Locacoes = await locacoes.CountAsync(ct),
            Contratacoes = await contratacoes.CountAsync(ct),
            Pedidos = await pedidos.CountAsync(ct),
            Pendentes = await locacoes.CountAsync(x => x.Status == StatusSolicitacao.Pendente, ct)
                + await contratacoes.CountAsync(x => x.Status == StatusSolicitacao.Pendente, ct)
                + await pedidos.CountAsync(x => x.Status == StatusSolicitacao.Pendente, ct),
            Aprovados = await pagamentos.CountAsync(x => x.Aprovado, ct),
            Recusados = await pagamentos.CountAsync(x => !x.Aprovado, ct),
            ValorAprovado = await pagamentos.Where(x => x.Aprovado).SumAsync(x => (decimal?)x.Valor, ct) ?? 0m
        });
    }
}
