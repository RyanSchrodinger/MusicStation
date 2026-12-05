using System;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Input;
namespace MusicStation.Desktop;
public sealed partial class PainelViewModel
{
    public sealed record ConversaDto(Guid Id, Guid Usuario1Id, Guid Usuario2Id, DateTime CriadoEmUtc);
    public sealed record MensagemDto(Guid Id, Guid RemetenteId, string Conteudo, DateTime CriadoEmUtc);
    public sealed record NotificacaoDto(Guid Id, string Titulo, string Conteudo, DateTime CriadoEmUtc, DateTime? LidaEmUtc);
    public sealed record ContatoDto(Guid Id, string NomeCompleto, string UserName);
    public sealed record ConversaLinha(Guid Id, string Titulo);
    public sealed record MensagemLinha(string Autor, string Conteudo, string Hora);
    public ConversaLinha[] Conversas { get; private set; } = [];
    public MensagemLinha[] MensagensChat { get; private set; } = [];
    public NotificacaoDto[] Notificacoes { get; private set; } = [];
    public ContatoDto[] Contatos { get; private set; } = [];
    public ContatoDto? ContatoSelecionado { get; set; }
    public ConversaLinha? ConversaSelecionada { get; set; }
    public NotificacaoDto? NotificacaoSelecionada { get; set; }
    public string BuscaContato { get; set; } = "";
    public string TextoMensagem { get; set; } = "";
    public string EstadoChat { get; private set; } = "";
    public int NaoLidas { get; private set; }
    public ICommand BuscarContatos { get; private set; } = null!;
    public ICommand CriarConversa { get; private set; } = null!;
    public ICommand AbrirConversa { get; private set; } = null!;
    public ICommand EnviarMensagem { get; private set; } = null!;
    public ICommand LerNotificacao { get; private set; } = null!;
    private void ConfigurarComunicacao()
    {
        BuscarContatos = new Comando(async _ => await OperacaoChat(async () => { Contatos = await api.GetFromJsonAsync<ContatoDto[]>("api/administracao/pessoas?pagina=1&busca=" + Uri.EscapeDataString(BuscaContato)) ?? []; }));
        CriarConversa = new Comando(async _ => await OperacaoChat(async () => { if (ContatoSelecionado is null) return; using var r = await api.PostAsync($"api/comunicacao/conversas/{ContatoSelecionado.Id}", null); r.EnsureSuccessStatusCode(); await ConsultarChat(); }));
        AbrirConversa = new Comando(async _ => await OperacaoChat(ConsultarMensagens));
        EnviarMensagem = new Comando(async _ => await OperacaoChat(async () => { if (ConversaSelecionada is null || string.IsNullOrWhiteSpace(TextoMensagem)) return; using var r = await api.PostAsJsonAsync($"api/comunicacao/conversas/{ConversaSelecionada.Id}/mensagens", new { Conteudo = TextoMensagem.Trim() }); r.EnsureSuccessStatusCode(); TextoMensagem = ""; await ConsultarMensagens(); }));
        LerNotificacao = new Comando(async _ => await OperacaoChat(async () => { if (NotificacaoSelecionada is null) return; using var r = await api.PostAsync($"api/comunicacao/notificacoes/{NotificacaoSelecionada.Id}/ler", null); r.EnsureSuccessStatusCode(); await ConsultarChat(); }));
    }
    private async Task OperacaoChat(Func<Task> acao)
    {
        if (sessao is null || !Disponivel || Ocupado || !ExibirComunicacao) return;
        Ocupado = true; EstadoChat = "Consultando..."; Atualizar();
        try { await RenovarSeNecessarioAsync(); await acao(); EstadoChat = "Atualizado às " + DateTime.Now.ToString("HH:mm:ss"); }
        catch (Exception) { EstadoChat = "Operação não confirmada. Atualize antes de tentar novamente."; }
        finally { Ocupado = false; Atualizar(); }
    }
    private async Task ConsultarChat()
    {
        var id = sessao!.Conta.Id;
        var selecionada = ConversaSelecionada?.Id;
        var dados = await api.GetFromJsonAsync<ConversaDto[]>("api/comunicacao/conversas") ?? [];
        Conversas = dados.Select(c => { var outro = c.Usuario1Id == id ? c.Usuario2Id : c.Usuario1Id; return new ConversaLinha(c.Id, Contatos.FirstOrDefault(x => x.Id == outro)?.NomeCompleto ?? outro.ToString()); }).ToArray();
        ConversaSelecionada = Conversas.FirstOrDefault(c => c.Id == selecionada);
        Notificacoes = await api.GetFromJsonAsync<NotificacaoDto[]>("api/comunicacao/notificacoes") ?? [];
        NaoLidas = await api.GetFromJsonAsync<int>("api/comunicacao/notificacoes/nao-lidas");
        await ConsultarMensagens();
    }
    private async Task ConsultarMensagens()
    {
        MensagensChat = ConversaSelecionada is null ? [] : (await api.GetFromJsonAsync<MensagemDto[]>($"api/comunicacao/conversas/{ConversaSelecionada.Id}/mensagens") ?? []).Reverse().Select(m => new MensagemLinha(m.RemetenteId == sessao!.Conta.Id ? "Você" : "Contato", m.Conteudo, m.CriadoEmUtc.ToLocalTime().ToString("dd/MM HH:mm"))).ToArray();
    }
    private void LimparChat() { NaoLidas = 0; Conversas = []; MensagensChat = []; Notificacoes = []; Contatos = []; ContatoSelecionado = null; ConversaSelecionada = null; NotificacaoSelecionada = null; TextoMensagem = BuscaContato = EstadoChat = ""; }
}
