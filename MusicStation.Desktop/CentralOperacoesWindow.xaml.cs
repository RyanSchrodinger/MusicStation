using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
namespace MusicStation.Desktop;
public partial class CentralOperacoesWindow : Window
{
    private readonly PainelViewModel modelo;
    private int pagina = 1, total;
    private bool ocupado;
    private string termo = "";
    public CentralOperacoesWindow(PainelViewModel modelo)
    {
        this.modelo = modelo;
        InitializeComponent();
        Financeiro.Visibility = modelo.PodeConsultarFinanceiro ? Visibility.Visible : Visibility.Collapsed;
        Modulo.ItemsSource = modelo.ModulosOperacionais;
        Loaded += (_, _) => Modulo.SelectedIndex = 0;
    }
    private async Task Carregar()
    {
        if (ocupado || Modulo.SelectedItem is not PainelViewModel.ModuloOperacional modulo) return;
        ocupado = true; Modulo.IsEnabled = Anterior.IsEnabled = Proxima.IsEnabled = false;
        Tabela.ItemsSource = null; Estado.Text = "Consultando..."; total = 0;
        try
        {
            var dados = await modelo.ConsultarOperacoesAsync(modulo.Rota, pagina, termo);
            total = dados.Total; Tabela.ItemsSource = dados.Itens;
            Estado.Text = $"{total} registro(s) | Página {pagina} de {Math.Max(1, (total + 19) / 20)}";
        }
        catch (Exception ex) { Estado.Text = ex.Message; }
        finally { ocupado = false; Modulo.IsEnabled = true; Anterior.IsEnabled = pagina > 1; Proxima.IsEnabled = pagina * 20 < total; }
    }
    private async void Modulo_Changed(object sender, SelectionChangedEventArgs e) { if (ocupado) return; pagina = 1; Busca.Clear(); termo = ""; await Carregar(); }
    private async void Pesquisar_Click(object sender, RoutedEventArgs e) { if (ocupado) return; pagina = 1; termo = Busca.Text.Trim(); await Carregar(); }
    private async void Atualizar_Click(object sender, RoutedEventArgs e) => await Carregar();
    private async void Anterior_Click(object sender, RoutedEventArgs e) { if (!ocupado && pagina > 1) { pagina--; await Carregar(); } }
    private async void Proxima_Click(object sender, RoutedEventArgs e) { if (!ocupado && pagina * 20 < total) { pagina++; await Carregar(); } }
    private void Detalhes_Click(object sender, RoutedEventArgs e)
    {
        if (Tabela.SelectedItem is not PainelViewModel.LinhaOperacional item) return;
        MessageBox.Show(this, $"Identificador: {item.Id}\nNome: {item.Nome}\nReferência: {item.Referencia}\nSituação: {item.Status}\nValor: {item.Valor:N2}\nQuantidade: {item.Quantidade}", "Detalhes do registro");
    }
    private void Financeiro_Click(object sender, RoutedEventArgs e)
    {
        if (ocupado || !modelo.PodeConsultarFinanceiro) return;
        new IndicadoresComerciaisWindow(modelo) { Owner = this }.ShowDialog();
    }
}
