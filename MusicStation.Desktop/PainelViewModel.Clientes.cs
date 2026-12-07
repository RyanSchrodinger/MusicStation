using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Linq;
namespace MusicStation.Desktop;
public sealed partial class PainelViewModel
{
    public bool PodeGerenciarClientes => sessao?.Conta.Cargos.Any(c => c is "SuperAdministrador" or "GestaoPessoas") == true;
    public async Task<PaginaClientes> ConsultarClientesAsync(int pagina, string busca, string ativo, string confirmado)
    {
        await RenovarSeNecessarioAsync();
        return await api.GetFromJsonAsync<PaginaClientes>($"api/administracao/clientes?pagina={pagina}&busca={Uri.EscapeDataString(busca)}&ativo={ativo}&confirmado={confirmado}") ?? throw new InvalidOperationException("Resposta vazia.");
    }
    public async Task<ResumoDto> ResumoClientesAsync()
    {
        await RenovarSeNecessarioAsync();
        return await api.GetFromJsonAsync<ResumoDto>("api/administracao/clientes/resumo") ?? throw new InvalidOperationException("Resposta vazia.");
    }
    public async Task<DetalhesCliente> DetalharClienteAsync(Guid id)
    {
        await RenovarSeNecessarioAsync();
        return await api.GetFromJsonAsync<DetalhesCliente>($"api/administracao/clientes/{id}") ?? throw new InvalidOperationException("Cliente não encontrado.");
    }
    public async Task AlterarClienteAsync(Guid id, bool ativo, string justificativa)
    {
        await RenovarSeNecessarioAsync();
        using var resposta = await api.PutAsJsonAsync($"api/administracao/pessoas/{id}/status", new { Ativo = ativo, Justificativa = justificativa });
        if (!resposta.IsSuccessStatusCode) throw new InvalidOperationException(Erro(resposta));
    }
    public sealed record ClienteDto(Guid Id, string NomeCompleto, string UserName, string Email, bool Ativo, bool EmailConfirmed, DateTime DataCriacao)
    {
        public string Situacao => Ativo ? "Ativo" : "Inativo";
        public string Confirmacao => EmailConfirmed ? "Confirmado" : "Pendente";
    }
    public sealed record PaginaClientes(int Total, ClienteDto[] Itens);
    public sealed record HistoricoCliente(Guid Id, DateTime Data, decimal Valor, string Status);
    public sealed record DetalhesCliente(ClienteDto Conta, HistoricoCliente[] Locacoes, HistoricoCliente[] Contratacoes);
}
