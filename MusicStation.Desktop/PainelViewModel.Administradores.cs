using System;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace MusicStation.Desktop;
public sealed partial class PainelViewModel
{
    public bool ExibirAdministradores => Pagina == "Administradores" && PodeGerenciarAdministradores;
    public bool PodeGerenciarAdministradores => sessao?.Conta.Cargos.Contains("SuperAdministrador") == true;
    public async Task<AdministradorDto[]> ListarAdministradoresAsync(int pagina)
    {
        await RenovarSeNecessarioAsync();
        return await api.GetFromJsonAsync<AdministradorDto[]>($"api/administracao/administradores?pagina={pagina}") ?? [];
    }
    public async Task<bool> CriarAdministradorAsync(string nome, string nomeUsuario, string email, string senha, string cargo)
    {
        await RenovarSeNecessarioAsync();
        using var resposta = await api.PostAsJsonAsync("api/administracao/administradores", new { nome, nomeUsuario, email, senha, cargo });
        if (resposta.IsSuccessStatusCode) return (await resposta.Content.ReadFromJsonAsync<ResultadoCadastro>())?.EmailEnviado == true;
        var corpo = await resposta.Content.ReadAsStringAsync();
        var codigo = (int)resposta.StatusCode;
        if (codigo == 401) throw new InvalidOperationException("Sessão expirada. Entre novamente.");
        if (codigo == 403) throw new InvalidOperationException("Sua conta não possui permissão para cadastrar administradores.");
        if (codigo == 400 || codigo == 409)
        {
            var mensagens = new List<string>();
            try
            {
                using var json = JsonDocument.Parse(corpo);
                var raiz = json.RootElement;
                if (raiz.ValueKind == JsonValueKind.String) mensagens.Add(raiz.GetString() ?? "");
                if (raiz.ValueKind == JsonValueKind.Object)
                {
                    if (raiz.TryGetProperty("errors", out var erros) && erros.ValueKind == JsonValueKind.Object)
                        foreach (var campo in erros.EnumerateObject())
                            if (campo.Value.ValueKind == JsonValueKind.Array)
                                foreach (var erro in campo.Value.EnumerateArray())
                                    if (erro.ValueKind == JsonValueKind.String) mensagens.Add(erro.GetString() ?? "");
                    if (mensagens.Count == 0 && raiz.TryGetProperty("title", out var titulo) && titulo.ValueKind == JsonValueKind.String) mensagens.Add(titulo.GetString() ?? "");
                }
            }
            catch (JsonException) { if (resposta.Content.Headers.ContentType?.MediaType == "text/plain") mensagens.Add(corpo); }
            var mensagem = string.Join("\n", mensagens.Where(x => !string.IsNullOrWhiteSpace(x)));
            if (mensagem.Length > 1500) mensagem = mensagem[..1500];
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(mensagem) ? $"Cadastro recusado (HTTP {codigo}). Confira os campos." : mensagem);
        }
        throw new InvalidOperationException($"Cadastro não confirmado (HTTP {codigo}). Atualize a lista antes de tentar novamente.");
    }
    public async Task<DetalhesAdministrador> DetalharAdministradorAsync(Guid id)
    {
        await RenovarSeNecessarioAsync();
        using var resposta = await api.GetAsync($"api/administracao/administradores/{id}");
        if (!resposta.IsSuccessStatusCode) throw new InvalidOperationException($"Consulta recusada (HTTP {(int)resposta.StatusCode}). Verifique se a API está atualizada e suas permissões.");
        return await resposta.Content.ReadFromJsonAsync<DetalhesAdministrador>() ?? throw new InvalidOperationException("Conta não encontrada.");
    }
    public async Task EditarAdministradorAsync(Guid id, string nome, string nomeUsuario, string email, string cargo, bool ativo, string justificativa)
    {
        await RenovarSeNecessarioAsync();
        using var resposta = await api.PutAsJsonAsync($"api/administracao/administradores/{id}", new { nome, nomeUsuario, email, cargo, ativo, justificativa });
        if (!resposta.IsSuccessStatusCode)
        {
            var texto = await resposta.Content.ReadAsStringAsync();
            throw new InvalidOperationException(resposta.Content.Headers.ContentType?.MediaType == "text/plain" && texto.Length < 1500 ? texto : $"Alteração recusada (HTTP {(int)resposta.StatusCode}). Confira os dados e suas permissões.");
        }
    }
    public async Task ReenviarConfirmacaoAdministradorAsync(Guid id)
    {
        await RenovarSeNecessarioAsync();
        using var resposta = await api.PostAsync($"api/administracao/administradores/{id}/reenviar-confirmacao", null);
        if (!resposta.IsSuccessStatusCode) throw new InvalidOperationException($"Envio não concluído (HTTP {(int)resposta.StatusCode}). Confira a configuração SMTP e o estado da conta.");
    }
    public sealed record ResultadoCadastro(Guid Id, bool EmailEnviado);
    public sealed record DetalhesAdministrador(Guid Id, string NomeCompleto, string UserName, string Email, bool Ativo, bool EmailConfirmed, DateTime DataCriacao, DateTime? UltimoAcesso, string[] Cargos);
    public sealed record AdministradorDto(Guid Id, string NomeCompleto, string UserName, string Email, bool Ativo, bool EmailConfirmed, string Cargo);
}
