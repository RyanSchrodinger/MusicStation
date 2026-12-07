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
    private Guid? idEdicao;
    private async void Detalhes_Click(object sender, RoutedEventArgs e)
    {
        if (!Conteudo.IsEnabled) return;
        if (Lista.SelectedItem is not PainelViewModel.AdministradorDto item) { MessageBox.Show("Selecione uma conta na tabela."); return; }
        await Executar(async () =>
        {
            FormularioCadastro.Visibility = Visibility.Collapsed; FormularioEdicao.Visibility = Visibility.Visible;
            idEdicao = null; SalvarEdicao.IsEnabled = false; EstadoEdicao.Text = "Carregando...";
            PainelViewModel.DetalhesAdministrador d;
            try { d = await modelo.DetalharAdministradorAsync(item.Id); }
            catch (Exception ex) { EstadoEdicao.Text = ex is InvalidOperationException ? ex.Message : "Falha ao consultar a API. Verifique a conexão."; return; }
            idEdicao = d.Id;
            EditarNome.Text = d.NomeCompleto; EditarUsuario.Text = d.UserName; EditarEmail.Text = d.Email;
            EditarCargo.ItemsSource = Cargo.ItemsSource;
            EditarCargo.SelectedItem = System.Linq.Enumerable.FirstOrDefault(d.Cargos);
            EditarAtivo.IsChecked = d.Ativo; EditarMotivo.Clear();
            ResumoConta.Text = $"Cadastro: {d.DataCriacao.ToLocalTime():g}\nÚltimo acesso: {d.UltimoAcesso?.ToLocalTime().ToString("g") ?? "Nunca"}\nE-mail: {(d.EmailConfirmed ? "Confirmado" : "Pendente")}\nCargos: {string.Join(", ", d.Cargos)}";
            SalvarEdicao.IsEnabled = !System.Linq.Enumerable.Contains(d.Cargos, "SuperAdministrador");
            EstadoEdicao.Text = SalvarEdicao.IsEnabled ? "" : "Conta protegida: somente consulta.";
            FormularioCadastro.Visibility = Visibility.Collapsed; FormularioEdicao.Visibility = Visibility.Visible;
        });
    }
    private void Voltar_Click(object sender, RoutedEventArgs e)
    {
        idEdicao = null; FormularioEdicao.Visibility = Visibility.Collapsed; FormularioCadastro.Visibility = Visibility.Visible;
    }
    private async void Salvar_Click(object sender, RoutedEventArgs e)
    {
        if (!Conteudo.IsEnabled || idEdicao is not Guid id || !SalvarEdicao.IsEnabled) return;
        if (EditarCargo.SelectedItem is not string cargo || string.IsNullOrWhiteSpace(EditarMotivo.Text)) { EstadoEdicao.Text = "Selecione o cargo e informe a justificativa."; return; }
        if (MessageBox.Show("Salvar alterações e invalidar as sessões desta conta?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        Conteudo.IsEnabled = false;
        try
        {
            await modelo.EditarAdministradorAsync(id, EditarNome.Text.Trim(), EditarUsuario.Text.Trim(), EditarEmail.Text.Trim(), cargo, EditarAtivo.IsChecked == true, EditarMotivo.Text.Trim());
            EditarMotivo.Clear(); EstadoEdicao.Text = "Alterações salvas.";
            try { await Carregar(); } catch { EstadoEdicao.Text = "Alterações salvas. Atualize a lista manualmente."; }
        }
        catch (InvalidOperationException ex) { EstadoEdicao.Text = ex.Message; }
        catch (Exception) { EstadoEdicao.Text = "Não foi possível confirmar a alteração. Atualize os dados antes de repetir."; }
        finally { Conteudo.IsEnabled = true; }
    }
}
