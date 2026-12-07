using System;
using System.Threading.Tasks;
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
    private async Task Executar(Func<Task> acao)
    {
        if (!Conteudo.IsEnabled) return;
        Conteudo.IsEnabled = false; Estado.Text = "Processando...";
        try { await acao(); Estado.Text = "Operação concluída."; }
        catch (Exception) { Estado.Text = "Operação não concluída. Verifique os dados, a sessão e as permissões."; }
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
        if (string.IsNullOrWhiteSpace(Nome.Text) || string.IsNullOrWhiteSpace(Usuario.Text) || string.IsNullOrWhiteSpace(Email.Text) || Senha.Password.Length < 12 || Cargo.SelectedItem is not string cargo) { Estado.Text = "Preencha todos os campos. A senha deve ter pelo menos 12 caracteres."; return; }
        var senha = Senha.Password; Senha.Clear();
        await Executar(async () => { await modelo.CriarAdministradorAsync(Nome.Text, Usuario.Text, Email.Text, senha, cargo); Nome.Clear(); Usuario.Clear(); Email.Clear(); pagina = 1; await Carregar(); });
    }
}
