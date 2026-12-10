using System;
using System.Threading.Tasks;
using System.Windows;
namespace MusicStation.Desktop;
public partial class PaginaClientes : System.Windows.Controls.UserControl
{
    private readonly PainelViewModel modelo;
    private int pagina = 1, total;
    private bool ocupado;
    private string busca = "", ativo = "", confirmado = "";
    public PaginaClientes(PainelViewModel modelo)
    {
        this.modelo = modelo; InitializeComponent(); Loaded += async (_, _) => await Carregar();
    }
    private async Task Carregar()
    {
        if (ocupado) return;
        ocupado = true; Anterior.IsEnabled = Proxima.IsEnabled = false; Tabela.ItemsSource = null;
        try
        {
            var resumo = await modelo.ResumoClientesAsync();
            Total.Text = resumo.Total.ToString(); Ativos.Text = resumo.Ativos.ToString(); Confirmados.Text = resumo.Confirmados.ToString();
            var dados = await modelo.ConsultarClientesAsync(pagina, busca, ativo, confirmado);
            total = dados.Total;
            Tabela.ItemsSource = dados.Itens;
            Estado.Text = $"Página {pagina} • {total} cliente(s) encontrados";
        }
        catch (Exception ex) { total = 0; Estado.Text = "Consulta não concluída: " + ex.Message; }
        finally { ocupado = false; Anterior.IsEnabled = pagina > 1; Proxima.IsEnabled = pagina * 20 < total; }
    }
    private async void Pesquisar_Click(object sender, RoutedEventArgs e)
    {
        if (ocupado) return;
        pagina = 1; busca = Busca.Text.Trim(); ativo = FiltroStatus.SelectedIndex switch { 1 => "true", 2 => "false", _ => "" }; confirmado = FiltroEmail.SelectedIndex switch { 1 => "true", 2 => "false", _ => "" }; await Carregar();
    }
    private async void Anterior_Click(object sender, RoutedEventArgs e) { if (!ocupado && pagina > 1) { pagina--; await Carregar(); } }
    private async void Proxima_Click(object sender, RoutedEventArgs e) { if (!ocupado && pagina * 20 < total) { pagina++; await Carregar(); } }
    private async void Detalhes_Click(object sender, RoutedEventArgs e)
    {
        if (ocupado || Tabela.SelectedItem is not PainelViewModel.ClienteDto cliente) return;
        ocupado = true;
        try { var detalhes = await modelo.DetalharClienteAsync(cliente.Id); new DetalhesClienteWindow(modelo, detalhes) { Owner = Window.GetWindow(this) }.ShowDialog(); }
        catch (Exception ex) { Estado.Text = ex.Message; }
        finally { ocupado = false; }
        await Carregar();
    }
}
