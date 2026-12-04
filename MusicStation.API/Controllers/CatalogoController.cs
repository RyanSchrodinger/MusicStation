using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using MusicStation.Contracts.Catalogo;
using MusicStation.Domain.Catalogo;
using MusicStation.Domain.Perfis;
using MusicStation.Domain.Seguranca;
using MusicStation.Infrastructure.Persistencia;

namespace MusicStation.API.Controllers;

[ApiController, Route("api/catalogo"), Authorize]
public class CatalogoController(MusicStationDbContext db) : ControllerBase
{
    private Guid UsuarioId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPut("profissional")]
    public async Task<IActionResult> SalvarProfissional(ProfissionalRequisicao r)
    {
        var p = await db.Set<Profissional>().FindAsync(UsuarioId);
        if (p is null) { p = new Profissional { UsuarioId = UsuarioId }; db.Add(p); }
        p.NomeArtistico = r.NomeArtistico.Trim(); p.Descricao = r.Descricao ?? "";
        p.Status = StatusVerificacao.Pendente;
        await db.SaveChangesAsync(); return Ok(p);
    }

    [HttpPost("empresas")]
    public async Task<IActionResult> CriarEmpresa(NomeRequisicao r)
    {
        var e = new Empresa { ResponsavelId = UsuarioId, Nome = r.Nome.Trim() };
        db.Add(e); await db.SaveChangesAsync(); return Ok(e);
    }

    [HttpPut("empresas/{id:guid}")]
    public async Task<IActionResult> EditarEmpresa(Guid id, NomeRequisicao r)
    {
        var e = await db.Set<Empresa>().SingleOrDefaultAsync(x => x.Id == id && x.ResponsavelId == UsuarioId);
        if (e is null) return NotFound();
        e.Nome = r.Nome.Trim(); e.Status = StatusVerificacao.Pendente;
        await db.SaveChangesAsync(); return Ok(e);
    }

    [HttpPost("bandas")]
    public async Task<IActionResult> CriarBanda(NomeRequisicao r)
    {
        var b = new Banda { ResponsavelId = UsuarioId, Nome = r.Nome.Trim() };
        db.Add(b); db.Add(new IntegranteBanda { BandaId = b.Id, UsuarioId = UsuarioId, Aceito = true });
        await db.SaveChangesAsync(); return Ok(b);
    }

    [HttpPost("bandas/{id:guid}/integrantes/{usuario:guid}")]
    public async Task<IActionResult> Convidar(Guid id, Guid usuario)
    {
        if (!await db.Set<Banda>().AnyAsync(x => x.Id == id && x.ResponsavelId == UsuarioId)) return NotFound();
        if (!await db.Users.AnyAsync(x => x.Id == usuario && x.Ativo && x.EmailConfirmed)) return NotFound();
        if (await db.Set<IntegranteBanda>().AnyAsync(x => x.BandaId == id && x.UsuarioId == usuario)) return Conflict();
        db.Add(new IntegranteBanda { BandaId = id, UsuarioId = usuario }); await db.SaveChangesAsync(); return NoContent();
    }

    [HttpPut("bandas/{id:guid}/aceitar")]
    public async Task<IActionResult> Aceitar(Guid id)
    {
        var i = await db.Set<IntegranteBanda>().FindAsync(id, UsuarioId);
        if (i is null) return NotFound(); i.Aceito = true; await db.SaveChangesAsync(); return NoContent();
    }

    [HttpPost("categorias"), Authorize(Policy = PermissoesSistema.ModerarConteudo)]
    public async Task<IActionResult> CriarCategoria(NomeRequisicao r)
    {
        var nome = r.Nome.Trim(); if (nome.Length > 100 || nome.Length == 0) return BadRequest();
        if (await db.Set<Categoria>().AnyAsync(x => x.Nome == nome)) return Conflict();
        var c = new Categoria { Nome = nome }; db.Add(c); await db.SaveChangesAsync(); return Ok(c);
    }

    [HttpGet("categorias"), AllowAnonymous]
    public async Task<IActionResult> Categorias() => Ok(await db.Set<Categoria>().AsNoTracking().OrderBy(x => x.Nome).ToListAsync());

    [HttpPost("servicos")]
    public async Task<IActionResult> CriarServico(ServicoRequisicao r)
    {
        if (!await db.Set<Profissional>().AnyAsync(x => x.UsuarioId == UsuarioId && x.Status == StatusVerificacao.Aprovado)) return Forbid();
        if (!await db.Set<Categoria>().AnyAsync(x => x.Id == r.CategoriaId)) return BadRequest();
        var s = new Servico { ProfissionalId = UsuarioId, CategoriaId = r.CategoriaId, Nome = r.Nome.Trim(), Preco = r.Preco, Ativo = r.Ativo };
        db.Add(s); await db.SaveChangesAsync(); return Ok(s);
    }

    [HttpPut("servicos/{id:guid}")]
    public async Task<IActionResult> EditarServico(Guid id, ServicoRequisicao r)
    {
        var s = await db.Set<Servico>().SingleOrDefaultAsync(x => x.Id == id && x.ProfissionalId == UsuarioId);
        if (s is null) return NotFound();
        if (!await db.Set<Profissional>().AnyAsync(x => x.UsuarioId == UsuarioId && x.Status == StatusVerificacao.Aprovado)) return Forbid();
        if (!await db.Set<Categoria>().AnyAsync(x => x.Id == r.CategoriaId)) return BadRequest();
        s.Nome = r.Nome.Trim(); s.CategoriaId = r.CategoriaId; s.Preco = r.Preco; s.Ativo = r.Ativo;
        await db.SaveChangesAsync(); return Ok(s);
    }

    [HttpGet("servicos"), AllowAnonymous]
    public async Task<IActionResult> BuscarServicos(string? busca, Guid? categoria, int pagina = 1)
    {
        if (pagina < 1 || pagina > 10000) return BadRequest();
        var q = from s in db.Set<Servico>().AsNoTracking() join p in db.Set<Profissional>() on s.ProfissionalId equals p.UsuarioId join u in db.Users on p.UsuarioId equals u.Id where s.Ativo && p.Status == StatusVerificacao.Aprovado && u.Ativo && u.EmailConfirmed select s;
        if (!string.IsNullOrWhiteSpace(busca)) q = q.Where(x => x.Nome.Contains(busca));
        if (categoria.HasValue) q = q.Where(x => x.CategoriaId == categoria.Value);
        return Ok(await q.OrderBy(x => x.Nome).ThenBy(x => x.Id).Skip((pagina-1)*20).Take(20).ToListAsync());
    }

    [HttpPost("empresas/{id:guid}/instrumentos")]
    public async Task<IActionResult> CriarInstrumento(Guid id, InstrumentoRequisicao r)
    {
        if (!await db.Set<Empresa>().AnyAsync(x => x.Id == id && x.ResponsavelId == UsuarioId && x.Status == StatusVerificacao.Aprovado)) return Forbid();
        var i = new Instrumento { EmpresaId = id, Nome = r.Nome.Trim(), Preco = r.Preco, Estoque = r.Estoque };
        db.Add(i); await db.SaveChangesAsync(); return Ok(i);
    }

    [HttpPost("portfolio")]
    public async Task<IActionResult> AdicionarPortfolio(PortfolioRequisicao r)
    {
        if (!await db.Set<Profissional>().AnyAsync(x => x.UsuarioId == UsuarioId && x.Status == StatusVerificacao.Aprovado)) return Forbid();
        if (!Uri.TryCreate(r.Url, UriKind.Absolute, out var url) || url.Scheme != "https") return BadRequest();
        var i = new ItemPortfolio { ProfissionalId = UsuarioId, Url = r.Url, Tipo = r.Tipo };
        db.Add(i); await db.SaveChangesAsync(); return Ok(i);
    }

    [HttpDelete("portfolio/{id:guid}")]
    public async Task<IActionResult> RemoverPortfolio(Guid id)
    {
        var i = await db.Set<ItemPortfolio>().SingleOrDefaultAsync(x => x.Id == id && x.ProfissionalId == UsuarioId);
        if (i is null) return NotFound(); db.Remove(i); await db.SaveChangesAsync(); return NoContent();
    }
}
