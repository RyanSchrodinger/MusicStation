using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStation.API.Autenticacao;
using MusicStation.Application.Autenticacao;
using MusicStation.Contracts.Autenticacao;

namespace MusicStation.API.Controllers;

[ApiController]
[Route("api/autenticacao")]
public sealed class AutenticacaoController(IAutenticacaoService servico, EmissorToken emissor) : ControllerBase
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
        var (token, expira) = emissor.Emitir(conta);
        return Ok(new LoginResposta(token, expira, Mapear(conta)));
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
