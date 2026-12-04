namespace MusicStation.Application.Autenticacao;

public record SessaoEmitida(Guid Id, string RefreshToken, DateTime ExpiraEmUtc, ContaAutenticada Conta);
public interface ISessaoService
{
    Task<SessaoEmitida?> CriarAsync(Guid usuarioId);
    Task<SessaoEmitida?> RenovarAsync(string token);
    Task RevogarAsync(Guid usuarioId, Guid sessaoId);
    Task<bool> ValidaAsync(Guid usuarioId, Guid sessaoId);
}
