using System.Net;
using System.Net.Mail;

namespace MusicStation.API.Seguranca;

public sealed class EmailService(IConfiguration configuracao)
{
    public async Task EnviarAsync(string destino, string assunto, string texto)
    {
        var host = configuracao["Smtp:Host"] ?? throw new InvalidOperationException("SMTP nao configurado.");
        var remetente = configuracao["Smtp:Remetente"] ?? throw new InvalidOperationException("Remetente nao configurado.");
        using var smtp = new SmtpClient(host, configuracao.GetValue("Smtp:Porta", 587))
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(configuracao["Smtp:Usuario"], configuracao["Smtp:Senha"])
        };
        using var mensagem = new MailMessage(remetente, destino, assunto, texto);
        await smtp.SendMailAsync(mensagem);
    }
}
