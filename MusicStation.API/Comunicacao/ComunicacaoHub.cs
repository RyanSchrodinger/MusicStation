using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MusicStation.API.Comunicacao;

[Authorize]
public sealed class ComunicacaoHub : Hub { }
