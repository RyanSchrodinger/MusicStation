using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStation.Domain.Seguranca;
using MusicStation.Infrastructure.Identidade;
using MusicStation.Infrastructure.Persistencia;
using MusicStation.Domain.Auditoria;
using System.Security.Claims;

namespace MusicStation.API.Controllers;

[ApiController]
[Route("api/administracao/administradores")]
[Authorize(Policy = PermissoesSistema.GerenciarAdministradores)]
public sealed class AdministradoresController(UserManager<Usuario> usuarios, MusicStationDbContext db, MusicStation.API.Seguranca.EmailService email, ILogger<AdministradoresController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int pagina = 1)
    {
        if (pagina is < 1 or > 100000) return BadRequest();
        var consulta = from u in db.Users join v in db.UserRoles on u.Id equals v.UserId
                       join c in db.Roles on v.RoleId equals c.Id
                       select new { u.Id, u.NomeCompleto, u.UserName, u.Email, u.Ativo, u.EmailConfirmed, Cargo = c.Name };
        return Ok(await consulta.OrderBy(x => x.NomeCompleto).ThenBy(x => x.Id).ThenBy(x => x.Cargo).Skip((pagina - 1)*20).Take(20).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Criar(Cadastro dados)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var operador)) return Unauthorized();
        if (!CargosSistema.Todos.Contains(dados.Cargo) || dados.Cargo == CargosSistema.SuperAdministrador) return BadRequest("Cargo não permitido.");
        var estrategia = db.Database.CreateExecutionStrategy();
        var resposta = await estrategia.ExecuteAsync<IActionResult>(async () =>
        {
            await using var transacao = await db.Database.BeginTransactionAsync();
            var usuario = new Usuario { NomeCompleto = dados.Nome.Trim(), UserName = dados.NomeUsuario.Trim(), Email = dados.Email.Trim(), Ativo = true, EmailConfirmed = false };
            var resultado = await usuarios.CreateAsync(usuario, dados.Senha);
            if (!resultado.Succeeded) return BadRequest(string.Join("; ", resultado.Errors.Select(x => x.Description)));
            resultado = await usuarios.AddToRoleAsync(usuario, dados.Cargo);
            if (!resultado.Succeeded) return BadRequest("Não foi possível atribuir o cargo.");
            db.Add(new RegistroAuditoria { AdministradorId = operador, EntidadeId = usuario.Id, Entidade = "Usuario", Acao = "CriarAdministrador", Justificativa = dados.Cargo });
            await db.SaveChangesAsync();
            await transacao.CommitAsync();
            return Ok(usuario.Id);
        });
        if (resposta is not OkObjectResult { Value: Guid id }) return resposta;
        var enviado = await EnviarConfirmacao(id);
        return Ok(new { Id = id, EmailEnviado = enviado });
    }
    private async Task<bool> EnviarConfirmacao(Guid id)
    {
        try
        {
            var conta = await usuarios.FindByIdAsync(id.ToString());
            if (conta is not { Ativo: true, EmailConfirmed: false }) return false;
            var token = await usuarios.GenerateEmailConfirmationTokenAsync(conta);
            await email.EnviarAsync(conta.Email!, "MusicStation - Confirmação", "Token de confirmação: " + token);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning("Falha no envio de confirmação: {Tipo}", ex.GetType().Name);
            return false;
        }
    }
    [HttpPost("{id:guid}/reenviar-confirmacao")]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("seguranca-conta")]
    public async Task<IActionResult> ReenviarConfirmacao(Guid id)
    {
        var conta = await usuarios.FindByIdAsync(id.ToString());
        if (conta is null || !(await usuarios.GetRolesAsync(conta)).Any(c => CargosSistema.Todos.Contains(c))) return NotFound();
        if (!conta.Ativo || conta.EmailConfirmed) return BadRequest("Conta inativa ou já confirmada.");
        if (!await EnviarConfirmacao(id)) return StatusCode(503, "Falha no envio. Verifique a configuração SMTP.");
        return NoContent();
    }
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Detalhes(Guid id)
    {
        var u = await usuarios.FindByIdAsync(id.ToString());
        if (u is null) return NotFound();
        var cargos = await usuarios.GetRolesAsync(u);
        if (!cargos.Any(c => CargosSistema.Todos.Contains(c))) return NotFound();
        return Ok(new { u.Id, u.NomeCompleto, u.UserName, u.Email, u.Ativo, u.EmailConfirmed,
            u.DataCriacao, u.UltimoAcesso, Cargos = cargos });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Editar(Guid id, Edicao dados)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var operador)) return Unauthorized();
        if (id == operador || !CargosSistema.Todos.Contains(dados.Cargo) || dados.Cargo == CargosSistema.SuperAdministrador)
            return BadRequest("Alteração não permitida.");
        if (string.IsNullOrWhiteSpace(dados.Nome) || string.IsNullOrWhiteSpace(dados.Justificativa)) return BadRequest("Informe nome e justificativa.");
        var estrategia = db.Database.CreateExecutionStrategy();
        return await estrategia.ExecuteAsync<IActionResult>(async () =>
        {
            await using var transacao = await db.Database.BeginTransactionAsync();
            var u = await usuarios.FindByIdAsync(id.ToString());
            if (u is null) return NotFound();
            var cargos = await usuarios.GetRolesAsync(u);
            if (!cargos.Any(c => CargosSistema.Todos.Contains(c))) return NotFound();
            if (cargos.Contains(CargosSistema.SuperAdministrador)) return BadRequest("Conta protegida.");
            u.NomeCompleto = dados.Nome.Trim();
            u.UserName = dados.NomeUsuario.Trim();
            if (!string.Equals(u.Email, dados.Email.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                u.Email = dados.Email.Trim();
                u.EmailConfirmed = false;
            }
            u.Ativo = dados.Ativo;
            var resultado = await usuarios.UpdateAsync(u);
            if (!resultado.Succeeded) return BadRequest(string.Join("; ", resultado.Errors.Select(e => e.Description)));
            var remover = cargos.Where(c => CargosSistema.Todos.Contains(c) && c != dados.Cargo).ToArray();
            if (remover.Length > 0)
            {
                resultado = await usuarios.RemoveFromRolesAsync(u, remover);
                if (!resultado.Succeeded) return Conflict("Não foi possível alterar os cargos.");
            }
            if (!cargos.Contains(dados.Cargo))
            {
                resultado = await usuarios.AddToRoleAsync(u, dados.Cargo);
                if (!resultado.Succeeded) return Conflict("Não foi possível atribuir o cargo.");
            }
            resultado = await usuarios.UpdateSecurityStampAsync(u);
            if (!resultado.Succeeded) return Conflict("Não foi possível invalidar as sessões.");
            db.Add(new RegistroAuditoria { AdministradorId = operador, EntidadeId = id, Entidade = "Usuario", Acao = "EditarAdministrador", Justificativa = dados.Justificativa.Trim() });
            await db.SaveChangesAsync();
            await transacao.CommitAsync();
            return NoContent();
        });
    }
    public sealed record Edicao([Required, StringLength(120)] string Nome, [Required, StringLength(30, MinimumLength=3)] string NomeUsuario, [Required, EmailAddress, StringLength(256)] string Email, [Required] string Cargo, bool Ativo, [Required, StringLength(1000)] string Justificativa);
    public sealed record Cadastro([Required, StringLength(120)] string Nome, [Required, StringLength(30, MinimumLength=3)] string NomeUsuario, [Required, EmailAddress, StringLength(256)] string Email, [Required, StringLength(128, MinimumLength=12)] string Senha, [Required] string Cargo);
}
