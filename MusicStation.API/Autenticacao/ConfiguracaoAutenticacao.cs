using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using MusicStation.Application.Autenticacao;
using MusicStation.Infrastructure.Identidade;

namespace MusicStation.API.Autenticacao;

public static class ConfiguracaoAutenticacao
{
    public static IServiceCollection AdicionarAutenticacaoMusicStation(this IServiceCollection services, IConfiguration config)
    {
        var chave = Convert.FromBase64String(config["Jwt:Chave"] ??
            throw new InvalidOperationException("Configure Jwt:Chave nos User Secrets."));
        if (chave.Length < 32) throw new InvalidOperationException("Chave JWT deve ter pelo menos 32 bytes.");
        var assinatura = new SymmetricSecurityKey(chave);
        services.AddSingleton(new EmissorToken(assinatura));
        services.AddHttpContextAccessor();
        services.AddIdentityCore<Usuario>().AddSignInManager();
        services.AddScoped<IAutenticacaoService, AutenticacaoService>();
        services.AddScoped<ISessaoService, SessaoService>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true, ValidIssuer = "MusicStation.API",
                ValidateAudience = true, ValidAudience = "MusicStation.Clientes",
                ValidateIssuerSigningKey = true, IssuerSigningKey = assinatura,
                ValidateLifetime = true, RequireExpirationTime = true,
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                ClockSkew = TimeSpan.FromSeconds(30), NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async contexto =>
                {
                    var id = contexto.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    var sid = contexto.Principal?.FindFirst("sid")?.Value;
                    var servico = contexto.HttpContext.RequestServices.GetRequiredService<ISessaoService>();
                    if (!Guid.TryParse(id, out var guid) || !Guid.TryParse(sid, out var sessaoId) ||
                        !await servico.ValidaAsync(guid, sessaoId))
                        contexto.Fail("Conta indisponivel.");
                }
            };
        });
        return services;
    }
}
