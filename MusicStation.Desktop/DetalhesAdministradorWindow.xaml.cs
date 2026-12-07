using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
namespace MusicStation.Desktop;
public partial class DetalhesAdministradorWindow : Window
{
    private readonly PainelViewModel modelo;
    private readonly Guid id;
    private PainelViewModel.DetalhesAdministrador? dados;
    private bool ocupado;
    public bool Alterado { get; private set; }
    public DetalhesAdministradorWindow(PainelViewModel modelo, PainelViewModel.AdministradorDto item)
    {
        InitializeComponent(); this.modelo = modelo; id = item.Id;
        Cargo.ItemsSource = new[] { "Suporte", "Financeiro", "Moderacao", "Verificacao", "GestaoPessoas" };
        Titulo.Text = item.NomeCompleto; UsuarioResumo.Text = item.UserName; EmailResumo.Text = item.Email;
        CargoResumo.Text = item.Cargo; Subtitulo.Text = "Administrador · " + item.Cargo;
        Avatar.Text = Iniciais(item.NomeCompleto); MostrarStatus(item.Ativo, item.EmailConfirmed);
        CadastroResumo.Text = AcessoResumo.Text = "Carregando...";
        Loaded += async (_, _) => await Executar(Carregar);
        Closing += (_, e) => { if (ocupado) e.Cancel = true; };
    }
    private static string Iniciais(string nome) => string.Concat(nome.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(p => char.ToUpperInvariant(p[0])));
    private void MostrarStatus(bool ativo, bool confirmado)
    {
        Status.Text = ativo ? "● Conta ativa" : "● Conta inativa";
        Status.Foreground = ativo ? Brushes.LightGreen : Brushes.LightPink;
        ConfirmacaoResumo.Text = confirmado ? "Confirmado" : "Pendente";
    }
    private async Task Executar(Func<Task> acao)
    {
        if (ocupado) return;
        ocupado = true; Acoes.IsEnabled = Formulario.IsEnabled = false; Estado.Text = "Processando...";
        try { await acao(); }
        catch (InvalidOperationException ex) { Estado.Text = ex.Message; }
        catch (Exception) { Estado.Text = "Não foi possível concluir a operação. Confira a API e tente atualizar os detalhes."; }
        finally { ocupado = false; Acoes.IsEnabled = Formulario.IsEnabled = true; }
    }
    private async Task Carregar()
    {
        dados = null; Editar.IsEnabled = Alternar.IsEnabled = Reenviar.IsEnabled = false;
        var d = await modelo.DetalharAdministradorAsync(id); dados = d;
        Titulo.Text = d.NomeCompleto; Avatar.Text = Iniciais(d.NomeCompleto); UsuarioResumo.Text = d.UserName; EmailResumo.Text = d.Email;
        CargoResumo.Text = string.Join(", ", d.Cargos); Subtitulo.Text = "Administrador · " + CargoResumo.Text;
        MostrarStatus(d.Ativo, d.EmailConfirmed); CadastroResumo.Text = d.DataCriacao.ToLocalTime().ToString("g");
        AcessoResumo.Text = d.UltimoAcesso?.ToLocalTime().ToString("g") ?? "Nunca acessou";
        Editar.IsEnabled = Alternar.IsEnabled = !d.Cargos.Contains("SuperAdministrador");
        Reenviar.IsEnabled = d.Ativo && !d.EmailConfirmed; Alternar.Content = d.Ativo ? "Desativar conta" : "Ativar conta";
        Estado.Text = Editar.IsEnabled ? "" : "Conta protegida: somente consulta.";
    }
    private void AbrirEdicao(bool alternar)
    {
        if (dados is not { } d || !Editar.IsEnabled) return;
        Nome.Text = d.NomeCompleto; Usuario.Text = d.UserName; Email.Text = d.Email; Cargo.SelectedItem = d.Cargos.FirstOrDefault();
        Ativo.IsChecked = alternar ? !d.Ativo : d.Ativo; Motivo.Clear(); Acoes.Visibility = Visibility.Collapsed; Formulario.Visibility = Visibility.Visible;
        Estado.Text = alternar ? "Informe a justificativa e salve para confirmar a mudança de status." : "";
    }
    private void Editar_Click(object sender, RoutedEventArgs e) => AbrirEdicao(false);
    private void Alternar_Click(object sender, RoutedEventArgs e) => AbrirEdicao(true);
    private void Cancelar_Click(object sender, RoutedEventArgs e) { Formulario.Visibility = Visibility.Collapsed; Acoes.Visibility = Visibility.Visible; Estado.Text = ""; }
    private void Fechar_Click(object sender, RoutedEventArgs e) { if (!ocupado) Close(); }
    private async void Atualizar_Click(object sender, RoutedEventArgs e) => await Executar(Carregar);
    private async void Reenviar_Click(object sender, RoutedEventArgs e) => await Executar(async () => { await modelo.ReenviarConfirmacaoAdministradorAsync(id); Estado.Text = "Envio aceito pelo servidor SMTP. Confira a caixa de entrada e spam."; });
    private async void Salvar_Click(object sender, RoutedEventArgs e)
    {
        if (Cargo.SelectedItem is not string cargo || string.IsNullOrWhiteSpace(Motivo.Text)) { Estado.Text = "Selecione o cargo e informe a justificativa."; return; }
        await Executar(async () => {
            await modelo.EditarAdministradorAsync(id, Nome.Text.Trim(), Usuario.Text.Trim(), Email.Text.Trim(), cargo, Ativo.IsChecked == true, Motivo.Text.Trim());
            Alterado = true; Formulario.Visibility = Visibility.Collapsed; Acoes.Visibility = Visibility.Visible;
            try { await Carregar(); Estado.Text = "Alterações salvas."; } catch { Estado.Text = "Alterações salvas. Atualize os detalhes."; }
        });
    }
}
