using System.Security.Claims;
using MusicStation.Domain.Auditoria;
using MusicStation.Infrastructure.Identidade;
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
    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlteracaoStatus dados)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var administrador)) return Unauthorized();
        if (id == administrador) return BadRequest("Não é permitido alterar a própria conta.");
        var motivo = dados.Justificativa?.Trim();
        if (string.IsNullOrWhiteSpace(motivo) || motivo.Length > 1000) return BadRequest("Informe uma justificativa de até 1000 caracteres.");
        var usuario = await db.Users.SingleOrDefaultAsync(x => x.Id == id);
        if (usuario is null) return NotFound();
        var administrativo = await (from vinculo in db.UserRoles join cargo in db.Roles on vinculo.RoleId equals cargo.Id
            where vinculo.UserId == id select cargo.Name).AnyAsync();
        if (administrativo) return Forbid();
        if (usuario.Ativo == dados.Ativo) return Conflict();
        usuario.Ativo = dados.Ativo;
        usuario.SecurityStamp = Guid.NewGuid().ToString("N");
        usuario.ConcurrencyStamp = Guid.NewGuid().ToString("N");
        db.Add(new RegistroAuditoria { AdministradorId = administrador, EntidadeId = id,
            Entidade = "Usuario", Acao = dados.Ativo ? "Ativar" : "Desativar", Justificativa = motivo });
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(); }
        return NoContent();
    }
    public sealed record AlteracaoStatus(bool Ativo, string Justificativa);
}
