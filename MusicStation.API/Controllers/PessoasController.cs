using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStation.Domain.Seguranca;
using MusicStation.Infrastructure.Persistencia;
namespace MusicStation.API.Controllers;
[ApiController, Authorize(Policy = PermissoesSistema.GerenciarUsuarios), Route("api/administracao/pessoas")]
public sealed class PessoasController(MusicStationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int pagina = 1, string? busca = null)
    {
        if (pagina is < 1 or > 10000 || busca?.Length > 120) return BadRequest();
        var consulta = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(x => x.NomeCompleto.Contains(termo) || x.UserName!.Contains(termo));
        }
        return Ok(await consulta.OrderBy(x => x.NomeCompleto).ThenBy(x => x.Id).Skip((pagina - 1) * 20).Take(20)
            .Select(x => new { x.Id, x.NomeCompleto, x.UserName, x.Ativo, x.DataCriacao }).ToListAsync());
    }
    [HttpGet("resumo")]
    public async Task<IActionResult> Resumo() => Ok(new
    {
        Total = await db.Users.CountAsync(),
        Ativos = await db.Users.CountAsync(x => x.Ativo),
        Confirmados = await db.Users.CountAsync(x => x.EmailConfirmed)
    });
}
