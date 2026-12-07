using System;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
namespace MusicStation.Desktop;
public sealed partial class PainelViewModel : INotifyPropertyChanged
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
    public string Descricao => Pagina == "Visão geral" ? "Bem-vindo ao painel administrativo. Acompanhe os indicadores e as operações da plataforma." : "Consulte os módulos administrativos disponíveis.";
    public ICommand Navegar { get; }
    public ICommand Sair { get; }
    public PainelViewModel()
    {
        ConfigurarComunicacao();
        Navegar = new Comando(async p => { if (!Disponivel || Ocupado || (p?.ToString() == "Administradores" && !PodeGerenciarAdministradores)) { Atualizar(); return; } Pagina = p?.ToString() ?? "Visão geral"; PaginaAtual = 1; Atualizar(); await CarregarPaginaAsync(); });
        Recarregar = new Comando(async _ => await CarregarPaginaAsync());
        Proxima = new Comando(async _ => { if (!Ocupado && Linhas.Length == 20) { PaginaAtual++; await CarregarAsync(); } });
        Anterior = new Comando(async _ => { if (!Ocupado && PaginaAtual > 1) { PaginaAtual--; await CarregarAsync(); } });
        Aprovar = new Comando(async _ => await DecidirAsync(true));
        Rejeitar = new Comando(async _ => await DecidirAsync(false));
        AlterarStatus = new Comando(async _ => await AlterarStatusAsync());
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
        if (sessao is not null) await CarregarPaginaAsync();
    }
    private async Task SairAsync()
    {
        if (sessao is null || !Disponivel || Ocupado) return;
        Disponivel = false;
        try { await RenovarSeNecessarioAsync(); using var resposta = await api.PostAsync("api/autenticacao/sair", null); Mensagem = resposta.IsSuccessStatusCode ? "" : "Sessão local encerrada; revogação não confirmada."; }
        catch (Exception) { Mensagem = "Sessão local encerrada; revogação não confirmada."; }
        finally { sessao = null; LimparChat(); Linhas = []; Selecionado = null; Justificativa = ""; api.DefaultRequestHeaders.Authorization = null; Disponivel = true; Atualizar(); }
    }
    public sealed record ContaResposta(Guid Id, string Nome, string[] Cargos);
    public sealed record LoginResposta(string AccessToken, ContaResposta Conta, string RefreshToken, DateTime ExpiraEmUtc);
    private sealed class Comando(Action<object?> executar) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => executar(parameter);
    }
}
