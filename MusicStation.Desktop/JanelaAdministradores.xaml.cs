using System;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Windows.Media;
using System.Windows;
using System.Windows.Controls;
namespace MusicStation.Desktop;
public partial class JanelaAdministradores : UserControl
{
    private readonly PainelViewModel modelo;
    private int pagina = 1, quantidade;
    public JanelaAdministradores(PainelViewModel modelo)
    {
        InitializeComponent(); this.modelo = modelo;
        Cargo.ItemsSource = new[] { "Suporte", "Financeiro", "Moderacao", "Verificacao", "GestaoPessoas" };
        Cargo.SelectedIndex = 0;
        Loaded += async (_, _) => await Executar(Carregar);
    }
    private async Task Executar(Func<Task> acao, string sucesso = "Operação concluída.")
    {
        if (!Conteudo.IsEnabled) return;
        Conteudo.IsEnabled = false; Estado.Foreground = Brushes.LightGray; Estado.Text = "Processando...";
        try { await acao(); Estado.Foreground = Brushes.LightGreen; Estado.Text = sucesso; }
        catch (InvalidOperationException ex) { Estado.Foreground = Brushes.LightPink; Estado.Text = ex.Message; }
        catch (Exception) { Estado.Foreground = Brushes.LightPink; Estado.Text = "Não foi possível concluir a operação. Verifique a conexão e atualize a lista antes de tentar novamente."; }
        finally { Conteudo.IsEnabled = true; }
    }
    private async Task Carregar()
    {
        var dados = await modelo.ListarAdministradoresAsync(pagina);
        Lista.ItemsSource = dados; quantidade = dados.Length; Pagina.Text = $"Página {pagina}";
    }
    private async void Atualizar_Click(object sender, RoutedEventArgs e) => await Executar(Carregar);
    private async void Anterior_Click(object sender, RoutedEventArgs e) { if (pagina > 1) await Executar(async () => { pagina--; await Carregar(); }); }
    private async void Proxima_Click(object sender, RoutedEventArgs e) { if (quantidade == 20) await Executar(async () => { pagina++; await Carregar(); }); }
    private async void Cadastrar_Click(object sender, RoutedEventArgs e)
    {
        if (!Conteudo.IsEnabled) return;
        Estado.Foreground = Brushes.LightPink;
        if (string.IsNullOrWhiteSpace(Nome.Text)) { Estado.Text = "Informe o nome completo."; Nome.Focus(); return; }
        if (!System.Text.RegularExpressions.Regex.IsMatch(Usuario.Text.Trim(), @"^[a-zA-Z0-9._]{3,30}$")) { Estado.Text = "Usuário: use de 3 a 30 letras, números, pontos ou sublinhados."; Usuario.Focus(); return; }
        if (!new EmailAddressAttribute().IsValid(Email.Text.Trim()) || string.IsNullOrWhiteSpace(Email.Text)) { Estado.Text = "Informe um e-mail válido."; Email.Focus(); return; }
        if (Senha.Password.Length < 12) { Estado.Text = "A senha deve ter pelo menos 12 caracteres."; Senha.Focus(); return; }
        if (Cargo.SelectedItem is not string cargo) { Estado.Text = "Selecione um cargo."; Cargo.Focus(); return; }
        await Executar(async () =>
        {
            var enviado = await modelo.CriarAdministradorAsync(Nome.Text.Trim(), Usuario.Text.Trim(), Email.Text.Trim(), Senha.Password, cargo);
            Nome.Clear(); Usuario.Clear(); Email.Clear(); Senha.Clear(); Cargo.SelectedIndex = 0;
            pagina = 1;
            try { await Carregar(); }
            catch (Exception) { throw new InvalidOperationException("Administrador cadastrado, mas a lista não foi atualizada. Clique em Atualizar; não repita o cadastro."); }
            if (!enviado) throw new InvalidOperationException("Conta criada, mas o e-mail não foi enviado. Não repita o cadastro; solicite nova confirmação.");
        }, "Administrador cadastrado. Confirme o e-mail antes do primeiro acesso.");
    }
    private async void Detalhes_Click(object sender, RoutedEventArgs e)
    {
        if (!Conteudo.IsEnabled || Lista.SelectedItem is not PainelViewModel.AdministradorDto item) return;
        Conteudo.IsEnabled = false;
        try
        {
            var janela = new DetalhesAdministradorWindow(modelo, item) { Owner = Window.GetWindow(this) };
            janela.ShowDialog();
            if (janela.Alterado) await Carregar();
        }
        catch (Exception ex) { Estado.Text = ex is InvalidOperationException ? ex.Message : "Não foi possível abrir ou atualizar os detalhes."; }
        finally { Conteudo.IsEnabled = true; }
    }
    private void Linha_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is DataGridRow linha && linha.Item is PainelViewModel.AdministradorDto)
        {
            Lista.SelectedItem = linha.Item;
            e.Handled = true;
            Detalhes_Click(sender, e);
        }
    }
}
