using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MusicStation.API.Seguranca;
using MusicStation.Infrastructure.Identidade;

namespace MusicStation.API.Controllers;

[ApiController]
[Route("api/seguranca-conta")]
[EnableRateLimiting("seguranca-conta")]
public sealed class SegurancaContaController(UserManager<Usuario> usuarios, EmailService email) : ControllerBase
{
    [HttpPost("solicitar-confirmacao")]
    public async Task<IActionResult> SolicitarConfirmacao(EmailRequisicao dados)
    {
        var usuario = await usuarios.FindByEmailAsync(dados.Email.Trim());
        if (usuario is { Ativo: true, EmailConfirmed: false })
        {
            var token = await usuarios.GenerateEmailConfirmationTokenAsync(usuario);
            await email.EnviarAsync(usuario.Email!, "MusicStation - Confirmacao", "Token de confirmacao: " + token);
        }
        return Accepted();
    }

    [HttpPost("confirmar")]
    public async Task<IActionResult> Confirmar(TokenRequisicao dados)
    {
        var usuario = await usuarios.FindByEmailAsync(dados.Email.Trim());
        if (usuario is not { Ativo: true, EmailConfirmed: false }) return BadRequest();
        return (await usuarios.ConfirmEmailAsync(usuario, dados.Token)).Succeeded ? NoContent() : BadRequest();
    }

    [HttpPost("solicitar-recuperacao")]
    public async Task<IActionResult> SolicitarRecuperacao(EmailRequisicao dados)
    {
        var usuario = await usuarios.FindByEmailAsync(dados.Email.Trim());
        if (usuario is { Ativo: true, EmailConfirmed: true })
        {
            var token = await usuarios.GeneratePasswordResetTokenAsync(usuario);
            await email.EnviarAsync(usuario.Email!, "MusicStation - Recuperacao", "Token de recuperacao: " + token);
        }
        return Accepted();
    }

    [HttpPost("redefinir-senha")]
    public async Task<IActionResult> Redefinir(RedefinirRequisicao dados)
    {
        var usuario = await usuarios.FindByEmailAsync(dados.Email.Trim());
        if (usuario is not { Ativo: true, EmailConfirmed: true }) return BadRequest();
        var resultado = await usuarios.ResetPasswordAsync(usuario, dados.Token, dados.NovaSenha);
        return resultado.Succeeded ? NoContent() : BadRequest();
    }
}

public sealed record EmailRequisicao([Required, EmailAddress, StringLength(256)] string Email);
public sealed record TokenRequisicao([Required, EmailAddress, StringLength(256)] string Email, [Required, StringLength(2048)] string Token);
public sealed record RedefinirRequisicao([Required, EmailAddress, StringLength(256)] string Email, [Required, StringLength(2048)] string Token, [Required, StringLength(128, MinimumLength = 12)] string NovaSenha);
