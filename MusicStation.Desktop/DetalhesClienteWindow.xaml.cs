using System;
using System.Windows;
namespace MusicStation.Desktop;
public partial class DetalhesClienteWindow : Window
{
    private readonly PainelViewModel modelo;
    private readonly PainelViewModel.DetalhesCliente detalhes;
    public DetalhesClienteWindow(PainelViewModel modelo, PainelViewModel.DetalhesCliente detalhes)
    {
        this.modelo = modelo; this.detalhes = detalhes; InitializeComponent(); DataContext = detalhes;
        Alterar.Content = detalhes.Conta.Ativo ? "Desativar conta" : "Ativar conta";
    }
    private async void Alterar_Click(object sender, RoutedEventArgs e)
    {
        var motivo = Motivo.Text.Trim();
        if (motivo.Length == 0) { Estado.Text = "Informe a justificativa."; return; }
        if (MessageBox.Show("Confirma a alteração de acesso?", "MusicStation", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        Alterar.IsEnabled = false;
        try { await modelo.AlterarClienteAsync(detalhes.Conta.Id, !detalhes.Conta.Ativo, motivo); Close(); }
        catch (Exception ex) { Estado.Text = ex.Message; Alterar.IsEnabled = true; }
    }
}
