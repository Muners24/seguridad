using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace Negocios.Repositorios.HoraUniversitaria
{
    public class Correo
    {
        private readonly IConfiguration _config;

        public Correo(IConfiguration config)
        {
            _config = config;
        }

        public async Task<bool> EnviarCorreo(string correoDest, string subject, string body, bool isHtml = true)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_config["Email:UserName"]));
                email.To.Add(MailboxAddress.Parse(correoDest));
                email.Subject = subject;

                email.Body = isHtml
                    ? new TextPart(TextFormat.Html) { Text = body }
                    : new TextPart(TextFormat.Plain) { Text = body };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_config["Email:Host"], Convert.ToInt32(_config["Email:Port"]), SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_config["Email:UserName"], _config["Email:PassWord"]);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar correo: {ex.Message}");
                return false;
            }
        }
    }
}
