namespace MusicStation.Application.Autenticacao;

public record ContaAutenticada(Guid Id, string Nome, string NomeUsuario, string Email, string[] Cargos);
public interface IAutenticacaoService
{
    Task<bool> CadastrarAsync(string nome, string nomeUsuario, string email, string senha);
    Task<ContaAutenticada?> EntrarAsync(string identificador, string senha);
    Task<ContaAutenticada?> ObterAsync(Guid id);
}
