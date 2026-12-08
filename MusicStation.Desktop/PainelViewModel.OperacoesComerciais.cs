using System;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
namespace MusicStation.Desktop;
public sealed partial class PainelViewModel
{
    public sealed record ModuloOperacional(string Nome, string Rota, string Cargo);
    private static readonly ModuloOperacional[] CatalogoOperacional =
    [new("Profissionais", "profissionais", "Verificacao"), new("Empresas", "empresas", "Verificacao"),
     new("Serviços", "servicos", "Moderacao"), new("Instrumentos", "instrumentos", "Moderacao"),
     new("Locações", "locacoes", "Financeiro"), new("Contratações", "contratacoes", "Financeiro"),
     new("Pedidos", "pedidos", "Financeiro"), new("Pagamentos simulados", "pagamentos", "Financeiro")];
    public ModuloOperacional[] ModulosOperacionais => CatalogoOperacional.Where(x => sessao?.Conta.Cargos.Any(c => c == "SuperAdministrador" || c == x.Cargo) == true).ToArray();
    public bool PodeConsultarOperacoes => ModulosOperacionais.Length > 0;
    public sealed record LinhaOperacional(Guid Id, string Nome, string Referencia, string Status, decimal Valor, int Quantidade);
    public sealed record PaginaOperacional(int Total, LinhaOperacional[] Itens);
    public async Task<PaginaOperacional> ConsultarOperacoesAsync(string rota, int pagina, string busca)
    {
        if (!ModulosOperacionais.Any(x => x.Rota == rota)) throw new InvalidOperationException("Módulo não autorizado.");
        await RenovarSeNecessarioAsync();
        using var resposta = await api.GetAsync($"api/administracao/operacoes/{rota}?pagina={pagina}&busca={Uri.EscapeDataString(busca)}");
        if (!resposta.IsSuccessStatusCode) throw new InvalidOperationException(Erro(resposta));
        return await resposta.Content.ReadFromJsonAsync<PaginaOperacional>() ?? throw new InvalidOperationException("Resposta inválida.");
    }
    public bool PodeConsultarFinanceiro => sessao?.Conta.Cargos.Any(c => c is "SuperAdministrador" or "Financeiro") == true;
    public sealed record IndicadoresComerciais(int Locacoes, int Contratacoes, int Pedidos, int Pendentes, int Aprovados, int Recusados, decimal ValorAprovado);
    public async Task<IndicadoresComerciais> ConsultarIndicadoresComerciaisAsync()
    {
        if (!PodeConsultarFinanceiro) throw new InvalidOperationException("Módulo não autorizado.");
        await RenovarSeNecessarioAsync();
        using var resposta = await api.GetAsync("api/administracao/indicadores-comerciais");
        if (!resposta.IsSuccessStatusCode) throw new InvalidOperationException(Erro(resposta));
        return await resposta.Content.ReadFromJsonAsync<IndicadoresComerciais>() ?? throw new InvalidOperationException("Resposta inválida.");
    }
}
