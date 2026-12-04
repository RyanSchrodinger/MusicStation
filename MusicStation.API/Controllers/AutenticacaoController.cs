using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStation.API.Autenticacao;
using MusicStation.Application.Autenticacao;
using MusicStation.Contracts.Autenticacao;

namespace MusicStation.API.Controllers;

[ApiController]
[Route("api/autenticacao")]
public sealed class AutenticacaoController(IAutenticacaoService servico, EmissorToken emissor, ISessaoService sessoes) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastro(CadastroRequisicao dados)
    {
        if (!await servico.CadastrarAsync(dados.Nome, dados.NomeUsuario, dados.Email, dados.Senha))
            return BadRequest(new ProblemDetails { Title = "Nao foi possivel cadastrar a conta. Verifique os dados." });
        return StatusCode(201, new { mensagem = "Conta criada. Confirmacao de e-mail pendente." });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequisicao dados)
    {
        var conta = await servico.EntrarAsync(dados.Identificador, dados.Senha);
        if (conta is null) return Unauthorized(new ProblemDetails { Title = "Credenciais invalidas ou conta indisponivel." });
        var sessao = await sessoes.CriarAsync(conta.Id);
        return sessao is null ? Unauthorized() : Responder(sessao);
    }

    [AllowAnonymous]
    [HttpPost("renovar")]
    public async Task<IActionResult> Renovar(RenovarRequisicao dados)
    {
        var sessao = await sessoes.RenovarAsync(dados.RefreshToken);
        return sessao is null ? Unauthorized() : Responder(sessao);
    }

    [Authorize]
    [HttpPost("sair")]
    public async Task<IActionResult> Sair()
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ||
            !Guid.TryParse(User.FindFirstValue("sid"), out var sessaoId)) return Unauthorized();
        await sessoes.RevogarAsync(id, sessaoId);
        return NoContent();
    }

    private IActionResult Responder(SessaoEmitida sessao)
    {
        Response.Headers["Cache-Control"] = "no-store";
        var (token, expira) = emissor.Emitir(sessao.Conta, sessao.Id);
        return Ok(new LoginResposta(token, expira, Mapear(sessao.Conta), sessao.RefreshToken, sessao.ExpiraEmUtc));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return Unauthorized();
        var conta = await servico.ObterAsync(id);
        return conta is null ? Unauthorized() : Ok(Mapear(conta));
    }

    private static ContaResposta Mapear(ContaAutenticada conta) =>
        new(conta.Id, conta.Nome, conta.NomeUsuario, conta.Email, conta.Cargos);
}
