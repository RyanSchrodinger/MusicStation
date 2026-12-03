using Microsoft.AspNetCore.Authorization;

namespace MusicStation.Infrastructure.Identidade.Autorizacao;

public sealed record RequisitoPermissao(string Permissao) : IAuthorizationRequirement;
