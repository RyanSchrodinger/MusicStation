using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;

namespace MusicStation.Desktop;

public partial class ConfirmacaoEmailWindow : Window
{
    private static readonly HttpClient Api = new() { BaseAddress = new Uri("https://localhost:7011/"), Timeout = TimeSpan.FromSeconds(30) };
    public ConfirmacaoEmailWindow() => InitializeComponent();
    private async void Enviar_Click(object sender, RoutedEventArgs e) => await Executar(false);
    private async void Confirmar_Click(object sender, RoutedEventArgs e) => await Executar(true);
    private async Task Executar(bool confirmar)
    {
        var email = Email.Text.Trim();
        var codigo = Codigo.Text.Trim();
        if (!System.Net.Mail.MailAddress.TryCreate(email, out _) || (confirmar && !Regex.IsMatch(codigo, "^[0-9]{6}$")))
        { Estado.Text = "Informe um e-mail válido e, para confirmar, seis dígitos."; return; }
        Acoes.IsEnabled = false;
        Estado.Text = "Processando...";
        try
        {
            using var resposta = confirmar
                ? await Api.PostAsJsonAsync("api/seguranca-conta/confirmar", new { email, codigo })
                : await Api.PostAsJsonAsync("api/seguranca-conta/solicitar-confirmacao", new { email });
            if (resposta.IsSuccessStatusCode)
            {
                if (confirmar) { MessageBox.Show(this, "E-mail confirmado. Você já pode tentar entrar.", "MusicStation"); Close(); }
                else Estado.Text = "Se a conta estiver pendente e apta ao reenvio, receberá um código. Confira o spam.";
            }
            else Estado.Text = (int)resposta.StatusCode == 429 ? "Aguarde um minuto antes de tentar novamente." : (int)resposta.StatusCode >= 500 ? "Falha no servidor. Tente novamente mais tarde." : "Código inválido, expirado ou limite de tentativas atingido.";
        }
        catch (Exception) { Estado.Text = "Não foi possível conectar à API."; }
        finally { Acoes.IsEnabled = true; }
    }
}
