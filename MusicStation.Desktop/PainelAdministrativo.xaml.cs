using System.Windows;
namespace MusicStation.Desktop;
public partial class PainelAdministrativo : Window
{
    private readonly PainelViewModel modelo = new();
    public PainelAdministrativo()
    {
        InitializeComponent(); DataContext = modelo;
        Loaded += (_, _) => modelo.IniciarTempoReal();
        Closed += async (_, _) => await modelo.EncerrarTempoRealAsync();
    }
    private void Administradores_Click(object sender, RoutedEventArgs e)
    {
        if (!modelo.PodeGerenciarAdministradores) return;
        new JanelaAdministradores(modelo) { Owner = this }.ShowDialog();
    }
    private async void Entrar_Click(object sender, RoutedEventArgs e)
    {
        var senha = Senha.Password;
        Senha.Clear();
        await modelo.EntrarAsync(senha);
    }
}
