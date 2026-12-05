using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStation.Contracts.Administracao;
using MusicStation.Domain.Auditoria;
using MusicStation.Domain.Perfis;
using MusicStation.Domain.Seguranca;
using MusicStation.Infrastructure.Persistencia;
using System.Security.Claims;

namespace MusicStation.API.Controllers;

[ApiController, Authorize, Route("api/administracao/verificacao")]
public sealed class VerificacaoController(MusicStationDbContext db) : ControllerBase
{
    [HttpGet("profissionais"), Authorize(Policy = PermissoesSistema.VerificarProfissionais)]
    public async Task<IActionResult> Profissionais(int pagina = 1)
    {
        if (pagina is < 1 or > 10000) return BadRequest();
        return Ok(await db.Set<Profissional>().AsNoTracking().Where(x => x.Status == StatusVerificacao.Pendente)
            .OrderBy(x => x.UsuarioId).Skip((pagina - 1) * 20).Take(20).ToListAsync());
    }

    [HttpGet("empresas"), Authorize(Policy = PermissoesSistema.VerificarEmpresas)]
    public async Task<IActionResult> Empresas(int pagina = 1)
    {
        if (pagina is < 1 or > 10000) return BadRequest();
        return Ok(await db.Set<Empresa>().AsNoTracking().Where(x => x.Status == StatusVerificacao.Pendente)
            .OrderBy(x => x.Id).Skip((pagina - 1) * 20).Take(20).ToListAsync());
    }

    [HttpPut("profissionais/{id:guid}"), Authorize(Policy = PermissoesSistema.VerificarProfissionais)]
    public async Task<IActionResult> DecidirProfissional(Guid id, DecisaoVerificacao r)
    {
        if (!Validar(r)) return BadRequest("Informe a decisao e a justificativa em caso de rejeicao.");
        var p = await db.Set<Profissional>().FindAsync(id);
        if (p is null) return NotFound();
        if (p.Status != StatusVerificacao.Pendente) return Conflict();
        if (id == AdministradorId) return Forbid();
        p.Status = Status(r);
        Registrar(id, "Profissional", r);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("empresas/{id:guid}"), Authorize(Policy = PermissoesSistema.VerificarEmpresas)]
    public async Task<IActionResult> DecidirEmpresa(Guid id, DecisaoVerificacao r)
    {
        if (!Validar(r)) return BadRequest("Informe a decisao e a justificativa em caso de rejeicao.");
        var e = await db.Set<Empresa>().FindAsync(id);
        if (e is null) return NotFound();
        if (e.Status != StatusVerificacao.Pendente) return Conflict();
        if (e.ResponsavelId == AdministradorId) return Forbid();
        e.Status = Status(r);
        Registrar(id, "Empresa", r);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("auditoria"), Authorize(Policy = PermissoesSistema.ConsultarAuditoria)]
    public async Task<IActionResult> Auditoria(int pagina = 1)
    {
        if (pagina is < 1 or > 10000) return BadRequest();
        return Ok(await db.Set<RegistroAuditoria>().AsNoTracking().OrderByDescending(x => x.DataUtc)
            .ThenBy(x => x.Id).Skip((pagina - 1) * 20).Take(20).ToListAsync());
    }

    private Guid AdministradorId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private static bool Validar(DecisaoVerificacao r) => r.Aprovar.HasValue &&
        (r.Aprovar.Value || !string.IsNullOrWhiteSpace(r.Justificativa));
    private static StatusVerificacao Status(DecisaoVerificacao r) => r.Aprovar == true ? StatusVerificacao.Aprovado : StatusVerificacao.Rejeitado;
    private void Registrar(Guid id, string entidade, DecisaoVerificacao r) => db.Add(new RegistroAuditoria
    {
        AdministradorId = AdministradorId, EntidadeId = id, Entidade = entidade,
        Acao = Status(r).ToString(), Justificativa = r.Justificativa?.Trim() ?? ""
    });
}
