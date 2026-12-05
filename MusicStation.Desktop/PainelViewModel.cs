using System;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
namespace MusicStation.Desktop;
public sealed class PainelViewModel : INotifyPropertyChanged
{
    private readonly HttpClient api = new() { BaseAddress = new Uri("https://localhost:7011/"), Timeout = TimeSpan.FromSeconds(20) };
    private static readonly string[] Administradores = { "SuperAdministrador", "Suporte", "Financeiro", "Moderacao", "Verificacao", "GestaoPessoas" };
    private LoginResposta? sessao;
    public event PropertyChangedEventHandler? PropertyChanged;
    private void Atualizar() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
    public string Identificador { get; set; } = "";
    public string Mensagem { get; private set; } = "";
    public bool Disponivel { get; private set; } = true;
    public bool ExibirLogin => sessao is null;
    public bool ExibirPainel => sessao is not null;
    public string Nome => sessao?.Conta.Nome ?? "";
    public string Cargos => string.Join(", ", sessao?.Conta.Cargos ?? Array.Empty<string>());
    public string Pagina { get; private set; } = "Visão geral";
    public string Descricao => Pagina == "Visão geral" ? "Bem-vindo ao painel administrativo. Os indicadores serão integrados na próxima etapa." : "Módulo em preparação. A integração desta tela será realizada no próximo pacote.";
    public ICommand Navegar { get; }
    public ICommand Sair { get; }
    public PainelViewModel()
    {
        Navegar = new Comando(p => { Pagina = p?.ToString() ?? "Visão geral"; Atualizar(); });
        Sair = new Comando(async _ => await SairAsync());
    }
    public async Task EntrarAsync(string senha)
    {
        if (!Disponivel) return;
        if (string.IsNullOrWhiteSpace(Identificador) || string.IsNullOrEmpty(senha)) { Mensagem = "Preencha os campos."; Atualizar(); return; }
        Disponivel = false; Mensagem = ""; Atualizar();
        try
        {
            using var resposta = await api.PostAsJsonAsync("api/autenticacao/login", new { Identificador = Identificador.Trim(), Senha = senha });
            if (!resposta.IsSuccessStatusCode) { Mensagem = "Não foi possível entrar. Verifique suas credenciais e a situação da conta."; return; }
            var dados = await resposta.Content.ReadFromJsonAsync<LoginResposta>();
            if (dados is null) { Mensagem = "Resposta inválida da API."; return; }
            api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", dados.AccessToken);
            if (!dados.Conta.Cargos.Any(c => Administradores.Contains(c)))
            {
                try { using var revogacao = await api.PostAsync("api/autenticacao/sair", null); } finally { api.DefaultRequestHeaders.Authorization = null; }
                Mensagem = "Acesso exclusivo para administradores."; return;
            }
            sessao = dados; Pagina = "Visão geral";
        }
        catch (Exception) { Mensagem = "Falha na comunicação com a API. Verifique se ela está em execução e se o HTTPS está configurado."; }
        finally { Disponivel = true; Atualizar(); }
    }
    private async Task SairAsync()
    {
        if (sessao is null || !Disponivel) return;
        Disponivel = false;
        try { using var resposta = await api.PostAsync("api/autenticacao/sair", null); Mensagem = resposta.IsSuccessStatusCode ? "" : "Sessão local encerrada; revogação não confirmada."; }
        catch (Exception) { Mensagem = "Sessão local encerrada; revogação não confirmada."; }
        finally { sessao = null; api.DefaultRequestHeaders.Authorization = null; Disponivel = true; Atualizar(); }
    }
    public sealed record ContaResposta(string Nome, string[] Cargos);
    public sealed record LoginResposta(string AccessToken, ContaResposta Conta);
    private sealed class Comando(Action<object?> executar) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => executar(parameter);
    }
}
