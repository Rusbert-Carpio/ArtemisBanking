using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Settings;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net.Mail;
using System.Text;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace ArtemisBanking.Infrastructure.Shared.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendActivationEmailAsync(string toEmail, string userName, string activationToken)
        {
            var subject = "Activa tu cuenta en ArtemisBanking";
            var activationLink = $"https://localhost:7078/Login/Activate?token={activationToken}";

            var body = BuildActivationEmailBody(userName, activationLink);

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken)
        {
            var subject = "Restablecer contraseña - ArtemisBanking";
            var resetLink = $"https://localhost:7078/Login/ResetPassword?token={resetToken}";

            var body = BuildPasswordResetEmailBody(userName, resetLink);

            await SendEmailAsync(toEmail, subject, body);
        }

        private async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = htmlBody
            };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_emailSettings.SenderEmail, _emailSettings.Password);
                await client.SendAsync(message);
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }

        private string BuildActivationEmailBody(string userName, string activationLink)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: Arial, sans-serif; line-height: 1.6; color: #333; }");
            sb.AppendLine(".container { max-width: 600px; margin: 0 auto; padding: 20px; }");
            sb.AppendLine(".header { background-color: #0d6efd; color: white; padding: 20px; text-align: center; }");
            sb.AppendLine(".content { background-color: #f8f9fa; padding: 20px; margin-top: 20px; }");
            sb.AppendLine(".button { display: inline-block; padding: 12px 30px; background-color: #0d6efd; color: white; text-decoration: none; border-radius: 5px; margin: 20px 0; }");
            sb.AppendLine(".footer { text-align: center; margin-top: 30px; color: #6c757d; font-size: 12px; }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<div class='container'>");

            // Header
            sb.AppendLine("<div class='header'>");
            sb.AppendLine("<h1>🎉 Bienvenido a ArtemisBanking</h1>");
            sb.AppendLine("</div>");

            // Content
            sb.AppendLine("<div class='content'>");
            sb.AppendLine($"<p>Hola <strong>{userName}</strong>,</p>");
            sb.AppendLine("<p>Gracias por registrarte en ArtemisBanking, tu nueva red social.</p>");
            sb.AppendLine("<p>Para activar tu cuenta, haz clic en el siguiente botón:</p>");
            sb.AppendLine($"<a href='{activationLink}' class='button'>Activar mi cuenta</a>");
            sb.AppendLine("<p>Si el botón no funciona, copia y pega este enlace en tu navegador:</p>");
            sb.AppendLine($"<p style='word-break: break-all; color: #0d6efd;'>{activationLink}</p>");
            sb.AppendLine("<p style='margin-top: 20px;'>Si no creaste esta cuenta, puedes ignorar este correo.</p>");
            sb.AppendLine("</div>");

            // Footer
            sb.AppendLine("<div class='footer'>");
            sb.AppendLine("<p>Este es un correo automático, por favor no responder.</p>");
            sb.AppendLine("<p>&copy; 2026 ArtemisBanking - Tu Red Social</p>");
            sb.AppendLine("</div>");

            sb.AppendLine("</div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            return sb.ToString();
        }

        private string BuildPasswordResetEmailBody(string userName, string resetLink)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: Arial, sans-serif; line-height: 1.6; color: #333; }");
            sb.AppendLine(".container { max-width: 600px; margin: 0 auto; padding: 20px; }");
            sb.AppendLine(".header { background-color: #dc3545; color: white; padding: 20px; text-align: center; }");
            sb.AppendLine(".content { background-color: #f8f9fa; padding: 20px; margin-top: 20px; }");
            sb.AppendLine(".button { display: inline-block; padding: 12px 30px; background-color: #dc3545; color: white; text-decoration: none; border-radius: 5px; margin: 20px 0; }");
            sb.AppendLine(".warning { background-color: #fff3cd; border-left: 4px solid #ffc107; padding: 15px; margin: 15px 0; }");
            sb.AppendLine(".footer { text-align: center; margin-top: 30px; color: #6c757d; font-size: 12px; }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<div class='container'>");

            // Header
            sb.AppendLine("<div class='header'>");
            sb.AppendLine("<h1> Restablecer Contraseña</h1>");
            sb.AppendLine("</div>");

            // Content
            sb.AppendLine("<div class='content'>");
            sb.AppendLine($"<p>Hola <strong>{userName}</strong>,</p>");
            sb.AppendLine("<p>Recibimos una solicitud para restablecer la contraseña de tu cuenta en ArtemisBanking.</p>");
            sb.AppendLine("<p>Para crear una nueva contraseña, haz clic en el siguiente botón:</p>");
            sb.AppendLine($"<a href='{resetLink}' class='button'>Restablecer Contraseña</a>");
            sb.AppendLine("<p>Si el botón no funciona, copia y pega este enlace en tu navegador:</p>");
            sb.AppendLine($"<p style='word-break: break-all; color: #dc3545;'>{resetLink}</p>");

            sb.AppendLine("<div class='warning'>");
            sb.AppendLine("<p><strong>Importante:</strong></p>");
            sb.AppendLine("<p>• Este enlace es válido por 24 horas.</p>");
            sb.AppendLine("<p>• Tu cuenta ha sido temporalmente desactivada por seguridad.</p>");
            sb.AppendLine("<p>• Si no solicitaste este cambio, ignora este correo y tu cuenta permanecerá segura.</p>");
            sb.AppendLine("</div>");

            sb.AppendLine("</div>");

            // Footer
            sb.AppendLine("<div class='footer'>");
            sb.AppendLine("<p>Este es un correo automático, por favor no responder.</p>");
            sb.AppendLine("<p>&copy; 2026 ArtemisBanking - Tu Red Social</p>");
            sb.AppendLine("</div>");

            sb.AppendLine("</div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            return sb.ToString();
        }
    }
}