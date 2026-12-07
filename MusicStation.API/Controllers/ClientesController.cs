using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStation.Domain.Seguranca;
using MusicStation.Domain.Comercial;
using MusicStation.Infrastructure.Persistencia;

namespace MusicStation.API.Controllers;

[ApiController, Authorize(Policy = PermissoesSistema.GerenciarUsuarios)]
[Route("api/administracao/clientes")]
public sealed class ClientesController(MusicStationDbContext db) : ControllerBase
{
    private IQueryable<MusicStation.Infrastructure.Identidade.Usuario> Clientes => db.Users.AsNoTracking()
        .Where(u => db.Clientes.Any(c => c.UsuarioId == u.Id) && !db.UserRoles.Any(r => r.UserId == u.Id));

    [HttpGet]
    public async Task<IActionResult> Listar(int pagina = 1, string? busca = null, bool? ativo = null, bool? confirmado = null)
    {
        if (pagina is < 1 or > 10000 || busca?.Length > 120) return BadRequest();
        var q = Clientes;
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            q = q.Where(u => u.NomeCompleto.Contains(termo) || u.UserName!.Contains(termo) || u.Email!.Contains(termo));
        }
        if (ativo.HasValue) q = q.Where(u => u.Ativo == ativo.Value);
        if (confirmado.HasValue) q = q.Where(u => u.EmailConfirmed == confirmado.Value);
        return Ok(new { Total = await q.CountAsync(), Itens = await q.OrderBy(u => u.NomeCompleto).ThenBy(u => u.Id)
            .Skip((pagina - 1) * 20).Take(20).Select(u => new { u.Id, u.NomeCompleto, u.UserName, u.Email, u.Ativo, u.EmailConfirmed, u.DataCriacao }).ToListAsync() });
    }

    [HttpGet("resumo")]
    public async Task<IActionResult> Resumo() => Ok(new { Total = await Clientes.CountAsync(), Ativos = await Clientes.CountAsync(u => u.Ativo), Confirmados = await Clientes.CountAsync(u => u.EmailConfirmed) });

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Detalhar(Guid id)
    {
        var conta = await Clientes.Where(u => u.Id == id).Select(u => new { u.Id, u.NomeCompleto, u.UserName, u.Email, u.Ativo, u.EmailConfirmed, u.DataCriacao, u.UltimoAcesso }).SingleOrDefaultAsync();
        if (conta is null) return NotFound();
        var locacoes = await db.Set<Locacao>().AsNoTracking().Where(x => x.ClienteId == id).OrderByDescending(x => x.InicioUtc).Take(50).Select(x => new { x.Id, Data = x.InicioUtc, x.Valor, x.Status }).ToListAsync();
        var contratacoes = await db.Set<Contratacao>().AsNoTracking().Where(x => x.ClienteId == id).OrderByDescending(x => x.InicioUtc).Take(50).Select(x => new { x.Id, Data = x.InicioUtc, x.Valor, x.Status }).ToListAsync();
        return Ok(new { Conta = conta, Locacoes = locacoes.Select(x => new { x.Id, x.Data, x.Valor, Status = x.Status.ToString() }), Contratacoes = contratacoes.Select(x => new { x.Id, x.Data, x.Valor, Status = x.Status.ToString() }) });
    }
}
