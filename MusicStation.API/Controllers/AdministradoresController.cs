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
[Authorize(Roles = CargosSistema.SuperAdministrador)]
public sealed class AdministradoresController(UserManager<Usuario> usuarios, MusicStationDbContext db) : ControllerBase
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
        return await estrategia.ExecuteAsync<IActionResult>(async () =>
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
            return Ok(new { usuario.Id });
        });
    }
    public sealed record Cadastro([Required, StringLength(120)] string Nome, [Required, StringLength(30, MinimumLength=3)] string NomeUsuario, [Required, EmailAddress, StringLength(256)] string Email, [Required, StringLength(128, MinimumLength=12)] string Senha, [Required] string Cargo);
}
