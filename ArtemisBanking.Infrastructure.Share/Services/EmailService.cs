using ArtemisBanking.Core.Aplication.Dtos.Email;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Settings;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ArtemisBanking.Infrastructure.Shared.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _mailSettings;

        public EmailService(IOptions<EmailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;
        }

        public async Task SendAsync(EmailRequestDto emailRequestDto)
        {
            try
            {
                emailRequestDto.ToRange?.Add(emailRequestDto.To ?? "");

                MimeMessage email = new()
                {
                    Sender = MailboxAddress.Parse(_mailSettings.SenderEmail ?? ""),
                    Subject = emailRequestDto.Subject
                };

                foreach (var toItem in emailRequestDto.ToRange ?? [])
                {
                    email.To.Add(MailboxAddress.Parse(toItem));
                }

                BodyBuilder builder = new()
                {
                    HtmlBody = BuildHtmlTemplate(emailRequestDto.Subject, emailRequestDto.BodyLines)
                };

                email.Body = builder.ToMessageBody();

                using MailKit.Net.Smtp.SmtpClient smtpClient = new();
                await smtpClient.ConnectAsync(_mailSettings.SmtpServer, _mailSettings.SmtpPort, MailKit.Security.SecureSocketOptions.StartTls);
                await smtpClient.AuthenticateAsync(_mailSettings.SenderName, _mailSettings.Password);
                await smtpClient.SendAsync(email);
                await smtpClient.DisconnectAsync(true);
            }
            catch 
            {
                throw;
            }
        }

        private static string BuildHtmlTemplate(string? subject, IEnumerable<string>? bodyLines)
        {
            var sentAt = DateTime.Now;

            var bodyHtml = (bodyLines?.Any() ?? false)
                ? string.Concat(bodyLines.Select(line => $"<p class=\"mb-2\">{line}</p>"))
                : "<p class=\"text-muted\">No se proporcionó contenido para este mensaje.</p>";

            return $"""
            <!DOCTYPE html>
            <html lang="es">
            <head>
                <meta charset="UTF-8" />
                <meta name="viewport" content="width=device-width, initial-scale=1.0" />
                <title>{subject ?? "Notificación"} – Artemis Banking</title>
            </head>
            <body class="bg-light">

                <div class="container py-4" style="max-width:620px;">
                    <div class="card shadow-sm border-0 rounded-3 overflow-hidden">

                        <div class="card-header text-center py-4" style="background-color:#0d1b3e;">
                            <h1 class="fw-bold mb-1" style="color:#c9a84c; letter-spacing:2px;">
                                ARTEMIS BANKING
                            </h1>
                            <p class="mb-0 small" style="color:#a8b8d8;">Tu banco, siempre contigo</p>
                        </div>

                        <div class="card-body px-4 py-4">
                            <h5 class="fw-semibold border-start border-3 ps-2 mb-3" style="border-color:#c9a84c !important; color:#0d1b3e;">
                                {subject ?? "Notificación del sistema"}
                            </h5>

                            <div class="text-secondary" style="line-height:1.7;">
                                {bodyHtml}
                            </div>

                            <div class="alert alert-light border mt-4 mb-0 small" role="alert">
                                <div class="d-flex align-items-center gap-2 mb-1">
                                    <span>📅</span>
                                    <span><strong>Fecha de envío:</strong> {sentAt:dddd, dd 'de' MMMM 'de' yyyy}</span>
                                </div>
                                <div class="d-flex align-items-center gap-2">
                                    <span>🕐</span>
                                    <span><strong>Hora de envío:</strong> {sentAt:hh:mm:ss tt}</span>
                                </div>
                            </div>
                        </div>

                        <div class="card-footer text-center py-3 small" style="background-color:#0d1b3e; color:#6b85b0;">
                            © {sentAt.Year} <strong style="color:#c9a84c;">Artemis Banking</strong>. Todos los derechos reservados.<br />
                            Este es un mensaje automático, por favor no respondas a este correo.<br />
                        </div>
                    </div>
                </div>

            </body>
            </html>
            """;
        }
    }
}