using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
namespace MusicStation.Desktop;
public partial class PainelAdministrativo : Window
{
    private readonly PainelViewModel modelo = new();
    public PainelAdministrativo()
    {
        InitializeComponent(); DataContext = modelo;
        ItensMenu.AddHandler(RadioButton.CheckedEvent, new RoutedEventHandler(MenuOriginal_Checked));
        modelo.PropertyChanged += (_, _) => AtualizarPagina();
        Loaded += (_, _) => modelo.IniciarTempoReal();
        Closed += async (_, _) => await modelo.EncerrarTempoRealAsync();
    }
    private bool menuRecolhido;
    private string? ultimaPagina;
    private void AlternarMenu_Click(object sender, RoutedEventArgs e)
    {
        menuRecolhido = !menuRecolhido;
        ColunaMenu.Width = new GridLength(menuRecolhido ? 76 : 248);
        MarcaMenu.Visibility = SessaoMenu.Visibility = menuRecolhido ? Visibility.Collapsed : Visibility.Visible;
        foreach (var item in ItensMenu.Children)
        {
            if (item is TextBlock secao) secao.Visibility = menuRecolhido ? Visibility.Collapsed : Visibility.Visible;
            if (item is RadioButton radio && radio.Content is StackPanel painel && painel.Children.Count > 1)
                painel.Children[1].Visibility = menuRecolhido ? Visibility.Collapsed : Visibility.Visible;
        }
    }
    private void AtualizarPagina()
    {
        if (!modelo.ExibirPainel) FecharModulo();
        foreach (var item in ItensMenu.Children)
            if (item is RadioButton radio && radio.Tag is string rota && rota is not "clientes" and not "indicadores")
                radio.Visibility = System.Linq.Enumerable.Any(modelo.ModulosOperacionais, x => x.Rota == rota) ? Visibility.Visible : Visibility.Collapsed;
        if (!modelo.ExibirPainel || !modelo.ExibirAdministradores) AreaAdministradores.Content = null;
        else if (AreaAdministradores.Content is null) AreaAdministradores.Content = new JanelaAdministradores(modelo);
        if (ultimaPagina == modelo.Pagina) return;
        ultimaPagina = modelo.Pagina;
        RolagemPagina.ScrollToTop();
        if (SystemParameters.ClientAreaAnimation)
            RolagemPagina.BeginAnimation(OpacityProperty, new DoubleAnimation(0.65, 1, TimeSpan.FromMilliseconds(180)));
    }
    private void FecharModulo()
    {
        AreaModulo.Content = null;
        AreaModulo.Visibility = Visibility.Collapsed;
        AreaOriginal.Visibility = Visibility.Visible;
    }
    private void MenuOriginal_Click(object sender, RoutedEventArgs e) => FecharModulo();
    private void MenuOriginal_Checked(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is RadioButton radio && radio.Tag is null) FecharModulo();
    }
    private void Modulo_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not RadioButton radio || radio.Tag is not string rota || !modelo.ExibirPainel) return;
        UserControl? pagina = rota switch
        {
            "clientes" when modelo.PodeGerenciarClientes => new PaginaClientes(modelo),
            "indicadores" when modelo.PodeConsultarFinanceiro => new PaginaIndicadores(modelo),
            _ when System.Linq.Enumerable.Any(modelo.ModulosOperacionais, x => x.Rota == rota) => new PaginaOperacoes(modelo, rota),
            _ => null
        };
        if (pagina is null) return;
        AreaOriginal.Visibility = Visibility.Collapsed;
        AreaModulo.Content = pagina;
        AreaModulo.Visibility = Visibility.Visible;
        RolagemPagina.ScrollToTop();
    }
    private void ConfirmarEmail_Click(object sender, RoutedEventArgs e)
    {
        new ConfirmacaoEmailWindow { Owner = this }.ShowDialog();
    }
    private async void Entrar_Click(object sender, RoutedEventArgs e)
    {
        var senha = Senha.Password;
        Senha.Clear();
        await modelo.EntrarAsync(senha);
    }
}
