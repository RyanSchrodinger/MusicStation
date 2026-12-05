using System.Windows;
namespace MusicStation.Desktop;
public partial class PainelAdministrativo : Window
{
    private readonly PainelViewModel modelo = new();
    public PainelAdministrativo() { InitializeComponent(); DataContext = modelo; }
    private async void Entrar_Click(object sender, RoutedEventArgs e)
    {
        var senha = Senha.Password;
        Senha.Clear();
        await modelo.EntrarAsync(senha);
    }
}
