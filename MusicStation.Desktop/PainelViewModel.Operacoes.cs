using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace MusicStation.Desktop;

public sealed partial class PainelViewModel
{
    public bool ExibirPessoas => Pagina == "Gestão de pessoas";
    public bool ExibirComunicacao => Pagina == "Comunicação";
    public string Busca { get; set; } = "";
    public string TotalUsuarios { get; private set; } = "—";
    public string UsuariosAtivos { get; private set; } = "—";
    public string EmailsConfirmados { get; private set; } = "—";
    public double PercentualAtivos => int.TryParse(TotalUsuarios, out var total) && total > 0 && int.TryParse(UsuariosAtivos, out var ativos) ? 100.0 * ativos / total : 0;
    public double PercentualConfirmados => int.TryParse(TotalUsuarios, out var total) && total > 0 && int.TryParse(EmailsConfirmados, out var confirmados) ? 100.0 * confirmados / total : 0;
    public string EstadoResumo { get; private set; } = "";
    private async Task RenovarSeNecessarioAsync()
    {
        if (sessao is null) throw new InvalidOperationException();
        if (sessao.ExpiraEmUtc.ToUniversalTime() > DateTime.UtcNow.AddMinutes(1)) return;
        using var resposta = await api.PostAsJsonAsync("api/autenticacao/renovar", new { sessao.RefreshToken });
        resposta.EnsureSuccessStatusCode();
        sessao = await resposta.Content.ReadFromJsonAsync<LoginResposta>() ?? throw new InvalidOperationException();
        api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sessao.AccessToken);
    }
    private async Task CarregarPaginaAsync()
    {
        if (ExibirComunicacao) { await OperacaoChat(ConsultarChat); return; }
        if (!ExibirResumo) { await CarregarAsync(); return; }
        if (sessao is null || Ocupado || !Disponivel) return;
        Ocupado = true; TotalUsuarios = UsuariosAtivos = EmailsConfirmados = "—";
        EstadoResumo = "Consultando indicadores..."; Atualizar();
        try
        {
            await RenovarSeNecessarioAsync();
            using var resposta = await api.GetAsync("api/administracao/pessoas/resumo");
            if (!resposta.IsSuccessStatusCode) { EstadoResumo = Erro(resposta); return; }
            var dados = await resposta.Content.ReadFromJsonAsync<ResumoDto>() ?? throw new InvalidOperationException();
            TotalUsuarios = dados.Total.ToString(); UsuariosAtivos = dados.Ativos.ToString(); EmailsConfirmados = dados.Confirmados.ToString();
            EstadoResumo = "Atualizado às " + DateTime.Now.ToString("HH:mm:ss");
        }
        catch (Exception) { EstadoResumo = "Não foi possível atualizar os indicadores."; }
        finally { Ocupado = false; Atualizar(); }
    }
    public sealed record PessoaDto(Guid Id, string NomeCompleto, string UserName, bool Ativo, DateTime DataCriacao);
    public sealed record ResumoDto(int Total, int Ativos, int Confirmados);
}
