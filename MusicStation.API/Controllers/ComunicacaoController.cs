using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MusicStation.API.Comunicacao;
using MusicStation.Domain.Interacao;
using MusicStation.Infrastructure.Persistencia;

namespace MusicStation.API.Controllers;

[Authorize]
[ApiController]
[Route("api/comunicacao")]
public sealed class ComunicacaoController(MusicStationDbContext db, IHubContext<ComunicacaoHub> hub) : ControllerBase
{
    private Guid UsuarioId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private IQueryable<Conversa> MinhasConversas => db.Set<Conversa>().Where(c => c.Usuario1Id == UsuarioId || c.Usuario2Id == UsuarioId);

    [HttpGet("conversas")]
    public async Task<IActionResult> Conversas(int pagina = 1) => Ok(await MinhasConversas.AsNoTracking()
        .OrderByDescending(c => c.CriadoEmUtc).ThenBy(c => c.Id).Skip((Math.Clamp(pagina, 1, 10000)-1)*30).Take(30).ToListAsync());

    [HttpPost("conversas/{destinatario:guid}")]
    public async Task<IActionResult> Criar(Guid destinatario)
    {
        if (destinatario == UsuarioId) return BadRequest();
        if (!await db.Users.AnyAsync(u => u.Id == destinatario && u.Ativo && u.EmailConfirmed)) return NotFound();
        var existente = await MinhasConversas.FirstOrDefaultAsync(c => c.Usuario1Id == destinatario || c.Usuario2Id == destinatario);
        if (existente != null) return Ok(existente);
        var ids = new[] { UsuarioId, destinatario }.OrderBy(x => x).ToArray();
        var conversa = new Conversa { Usuario1Id = ids[0], Usuario2Id = ids[1] };
        db.Add(conversa);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict(); }
        return Ok(conversa);
    }

    [HttpGet("conversas/{id:guid}/mensagens")]
    public async Task<IActionResult> Mensagens(Guid id, int pagina = 1)
    {
        if (!await MinhasConversas.AnyAsync(c => c.Id == id)) return NotFound();
        return Ok(await db.Set<Mensagem>().AsNoTracking().Where(m => m.ConversaId == id)
            .OrderByDescending(m => m.CriadoEmUtc).ThenBy(m => m.Id).Skip((Math.Clamp(pagina,1,10000)-1)*50).Take(50).ToListAsync());
    }

    public sealed class Envio { public string Conteudo { get; set; } = ""; }

    [HttpPost("conversas/{id:guid}/mensagens")]
    public async Task<IActionResult> Enviar(Guid id, Envio dados)
    {
        var conteudo = dados.Conteudo?.Trim();
        if (string.IsNullOrEmpty(conteudo) || conteudo.Length > 4000) return BadRequest();
        var conversa = await MinhasConversas.FirstOrDefaultAsync(c => c.Id == id);
        if (conversa == null) return NotFound();
        var destino = conversa.Usuario1Id == UsuarioId ? conversa.Usuario2Id : conversa.Usuario1Id;
        if (!await db.Users.AnyAsync(u => u.Id == destino && u.Ativo && u.EmailConfirmed)) return Conflict();
        var mensagem = new Mensagem { ConversaId = id, RemetenteId = UsuarioId, Conteudo = conteudo };
        var notificacao = new Notificacao { UsuarioId = destino, Titulo = "Nova mensagem", Conteudo = "Você recebeu uma mensagem." };
        db.AddRange(mensagem, notificacao);
        await db.SaveChangesAsync();
        // Apenas um aviso sem conteúdo privado; clientes consultam a API novamente.
        await hub.Clients.Users(UsuarioId.ToString(), destino.ToString()).SendAsync("ComunicacaoAtualizada");
        return Ok(mensagem);
    }

    [HttpGet("notificacoes/nao-lidas")]
    public async Task<IActionResult> NaoLidas() => Ok(await db.Set<Notificacao>()
        .CountAsync(n => n.UsuarioId == UsuarioId && n.LidaEmUtc == null));

    [HttpGet("notificacoes")]
    public async Task<IActionResult> Notificacoes(int pagina = 1) => Ok(await db.Set<Notificacao>().AsNoTracking()
        .Where(n => n.UsuarioId == UsuarioId).OrderByDescending(n => n.CriadoEmUtc).ThenBy(n => n.Id)
        .Skip((Math.Clamp(pagina,1,10000)-1)*30).Take(30).ToListAsync());

    [HttpPost("notificacoes/{id:guid}/ler")]
    public async Task<IActionResult> Ler(Guid id)
    {
        var n = await db.Set<Notificacao>().FirstOrDefaultAsync(n => n.Id == id && n.UsuarioId == UsuarioId);
        if (n == null) return NotFound();
        n.LidaEmUtc ??= DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }
}
