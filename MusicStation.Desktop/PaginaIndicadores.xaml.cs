using System;
using System.Threading.Tasks;
using System.Windows;
namespace MusicStation.Desktop;
public partial class PaginaIndicadores : System.Windows.Controls.UserControl
{
    private readonly PainelViewModel modelo;
    public PaginaIndicadores(PainelViewModel modelo)
    {
        this.modelo = modelo;
        InitializeComponent();
        Loaded += async (_, _) => await CarregarAsync();
    }
    private async Task CarregarAsync()
    {
        if (!Atualizar.IsEnabled) return;
        Atualizar.IsEnabled = false; Estado.Text = "Consultando..."; DataContext = null;
        try { DataContext = await modelo.ConsultarIndicadoresComerciaisAsync(); Estado.Text = $"Atualizado às {DateTime.Now:HH:mm:ss}"; }
        catch (Exception ex) { Estado.Text = ex.Message; }
        finally { Atualizar.IsEnabled = true; }
    }
    private async void Atualizar_Click(object sender, RoutedEventArgs e) => await CarregarAsync();
}
