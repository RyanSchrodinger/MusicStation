using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MusicStation.Desktop;

public sealed partial class PainelViewModel
{
    public bool Ocupado { get; private set; }
    public bool ExibirResumo => Pagina == "Visão geral";
    public bool ExibirDecisao => Pagina is "Profissionais" or "Empresas";
    public bool ExibirLista => ExibirDecisao || Pagina == "Auditoria" || ExibirPessoas;
    public int PaginaAtual { get; private set; } = 1;
    public string EstadoLista { get; private set; } = "";
    public string Justificativa { get; set; } = "";
    public LinhaAdministrativa[] Linhas { get; private set; } = [];
    private LinhaAdministrativa? selecionado;
    public LinhaAdministrativa? Selecionado { get => selecionado; set { selecionado = value; PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(PodeAlterarStatus))); PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(AcaoStatus))); } }
    public ICommand Recarregar { get; }
    public ICommand Proxima { get; }
    public ICommand Anterior { get; }
    public ICommand Aprovar { get; }
    public ICommand Rejeitar { get; }
    private string Rota => ExibirPessoas ? "api/administracao/pessoas" : "api/administracao/verificacao/" + Pagina.ToLowerInvariant();

    private async Task CarregarAsync()
    {
        if (sessao is null || !Disponivel || Ocupado || !ExibirLista) return;
        Ocupado = true; Linhas = []; Selecionado = null; Justificativa = "";
        EstadoLista = "Carregando registros..."; Atualizar();
        try
        {
            await RenovarSeNecessarioAsync();
            using var resposta = await api.GetAsync($"{Rota}?pagina={PaginaAtual}" + (ExibirPessoas ? "&busca=" + Uri.EscapeDataString(Busca) : ""));
            if (!resposta.IsSuccessStatusCode) { EstadoLista = Erro(resposta); return; }
            if (ExibirPessoas)
                Linhas = (await resposta.Content.ReadFromJsonAsync<PessoaDto[]>() ?? []).Select(x => new LinhaAdministrativa(x.Id, x.NomeCompleto, x.UserName + (x.Ativo ? " | Ativo" : " | Inativo"), x.DataCriacao.ToString("dd/MM/yyyy"), x.Ativo)).ToArray();
            else if (Pagina == "Profissionais")
                Linhas = (await resposta.Content.ReadFromJsonAsync<ProfissionalDto[]>() ?? []).Select(x => new LinhaAdministrativa(x.UsuarioId, x.NomeArtistico, x.Descricao, "—")).ToArray();
            else if (Pagina == "Empresas")
                Linhas = (await resposta.Content.ReadFromJsonAsync<EmpresaDto[]>() ?? []).Select(x => new LinhaAdministrativa(x.Id, x.Nome, x.ResponsavelId.ToString(), "—")).ToArray();
            else
                Linhas = (await resposta.Content.ReadFromJsonAsync<AuditoriaDto[]>() ?? []).Select(x => new LinhaAdministrativa(x.Id, x.Acao + " / " + x.Entidade, x.Justificativa + " | Administrador: " + x.AdministradorId, x.DataUtc.ToString("dd/MM/yyyy HH:mm"))).ToArray();
            EstadoLista = Linhas.Length == 0 ? "Nenhum registro nesta página." : $"{Linhas.Length} registro(s) nesta página.";
        }
        catch (Exception) { EstadoLista = "Não foi possível consultar a API."; }
        finally { Ocupado = false; Atualizar(); }
    }

    private async Task DecidirAsync(bool aprovar)
    {
        if (sessao is null || !Disponivel || Ocupado || !ExibirDecisao || Selecionado is null) return;
        var item = Selecionado;
        var motivo = Justificativa.Trim();
        if (!aprovar && motivo.Length == 0) { EstadoLista = "Informe a justificativa."; Atualizar(); return; }
        if (MessageBox.Show($"Confirma a decisão sobre {item.Titulo}?", "Verificação", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        Ocupado = true; Atualizar();
        bool sucesso = false;
        try
        {
            await RenovarSeNecessarioAsync();
            using var resposta = await api.PutAsJsonAsync($"{Rota}/{item.Id}", new { Aprovar = aprovar, Justificativa = motivo });
            sucesso = resposta.IsSuccessStatusCode;
            EstadoLista = sucesso ? "Decisão registrada." : Erro(resposta);
        }
        catch (Exception) { EstadoLista = "Não foi possível confirmar a decisão. Atualize a lista antes de tentar novamente."; }
        finally { Ocupado = false; Atualizar(); }
        if (sucesso) { await CarregarAsync(); EstadoLista = "Decisão registrada. " + EstadoLista; Atualizar(); }
    }
    private static string Erro(HttpResponseMessage resposta) => (int)resposta.StatusCode switch
    {
        401 => "Sessão expirada. Entre novamente.", 403 => "Você não possui permissão para esta operação.",
        409 => "Registro já processado. Atualize a lista.", _ => $"Operação não concluída (HTTP {(int)resposta.StatusCode})."
    };
    public sealed record LinhaAdministrativa(Guid Id, string Titulo, string Detalhes, string Data, bool? Ativo = null);
    public sealed record ProfissionalDto(Guid UsuarioId, string NomeArtistico, string Descricao);
    public sealed record EmpresaDto(Guid Id, string Nome, Guid ResponsavelId);
    public sealed record AuditoriaDto(Guid Id, Guid AdministradorId, string Entidade, string Acao, string Justificativa, DateTime DataUtc);
}
