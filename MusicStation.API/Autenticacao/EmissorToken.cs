using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using MusicStation.Application.Autenticacao;

namespace MusicStation.API.Autenticacao;

public sealed class EmissorToken(SymmetricSecurityKey chave)
{
    public (string Token, DateTime ExpiraEmUtc) Emitir(ContaAutenticada conta, Guid sessaoId)
    {
        var agora = DateTime.UtcNow;
        var expira = agora.AddMinutes(15);
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, conta.Id.ToString()),
            new Claim("sid", sessaoId.ToString()), new Claim(ClaimTypes.Name, conta.NomeUsuario), new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) };
        var token = new JwtSecurityToken("MusicStation.API", "MusicStation.Clientes", claims,
            agora, expira, new SigningCredentials(chave, SecurityAlgorithms.HmacSha256));
        return (new JwtSecurityTokenHandler().WriteToken(token), expira);
    }
}
