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
                await smtpClient.AuthenticateAsync(_mailSettings.SenderEmail, _mailSettings.Password);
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
            var culture = new System.Globalization.CultureInfo("es-DO");
            var bodyHtml = (bodyLines?.Any() ?? false)
                ? string.Concat(bodyLines.Select(line =>
                    $"<p style='margin:0 0 10px 0; color:#333333; font-size:15px; line-height:1.6;'>{line}</p>"))
                : "";

            return $"""
                <!DOCTYPE html>
                <html lang="es">
                    <head>
                        <meta charset="UTF-8"/>
                        <meta name="viewport" content="width=device-width,initial-scale=1.0"/>
                        <title>{subject ?? "Notificación"} – Artemis Banking</title>
                    </head>
                    <body style="margin:0;padding:0;background-color:#f5f5f5;
                                 font-family:Arial,Helvetica,sans-serif;">

                        <table width="100%" cellpadding="0" cellspacing="0" border="0"
                               style="background:#f5f5f5;padding:24px 0;">
                            <tr><td align="center">

                                <table width="600" cellpadding="0" cellspacing="0" border="0"
                                       style="max-width:600px;width:100%;background:#ffffff;
                                              border-radius:4px;overflow:hidden;">

                                    <tr>
                                        <td align="center"
                                            style="background:#0f2847;padding:24px 40px 20px;">
                                            <p style="margin:0;color:#c9a84c;font-size:20px;
                                                      font-weight:700;letter-spacing:3px;">
                                                ARTEMIS BANKING
                                            </p>
                                            <p style="margin:4px 0 0;color:#a8b8d8;font-size:11px;
                                                      letter-spacing:1px;">
                                                Tu banco, siempre contigo
                                            </p>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center"
                                            style="padding:32px 40px 20px;">
                                            <h1 style="margin:0;color:#0f2847;font-size:22px;
                                                       font-weight:700;line-height:1.3;">
                                                {subject ?? "Notificación del sistema"}
                                            </h1>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style="padding:0 40px 24px;">
                                            {bodyHtml}
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style="padding:0 40px;">
                                            <hr style="border:none;border-top:1px solid #e8e8e8;margin:0;"/>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style="padding:20px 40px;">
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td style="color:#666666;font-size:13px;">
                                                        Fecha de envío
                                                    </td>
                                                    <td align="right"
                                                        style="color:#333333;font-size:13px;font-weight:600;">
                                                        {sentAt.ToString("dd 'de' MMMM 'de' yyyy", culture)}
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="color:#666666;font-size:13px;padding-top:6px;">
                                                        Hora de envío
                                                    </td>
                                                    <td align="right"
                                                        style="color:#333333;font-size:13px;
                                                               font-weight:600;padding-top:6px;">
                                                        {sentAt:hh:mm:ss tt}
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style="padding:0 40px;">
                                            <hr style="border:none;border-top:1px solid #e8e8e8;margin:0;"/>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center"
                                            style="padding:16px 40px 8px;">
                                            <p style="margin:0;font-size:12px;color:#666666;">
                                                <a href="#" style="color:#0f2847;text-decoration:none;">
                                                    Contacto y ayuda
                                                </a>
                                                &nbsp;|&nbsp;
                                                <a href="#" style="color:#0f2847;text-decoration:none;">
                                                    Seguridad
                                                </a>
                                                &nbsp;|&nbsp;
                                                <a href="#" style="color:#0f2847;text-decoration:none;">
                                                    Aplicaciones
                                                </a>
                                            </p>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center"
                                            style="padding:12px 40px 24px;">
                                            <p style="margin:0 0 6px;color:#999999;font-size:11px;
                                                      line-height:1.6;text-align:center;">
                                                Artemis Banking tiene el compromiso de prevenir los correos
                                                electrónicos fraudulentos. Los correos siempre contendrán
                                                tu nombre completo.
                                            </p>
                                            <p style="margin:0;color:#999999;font-size:11px;
                                                      text-align:center;">
                                                No respondas a este correo electrónico. Para ponerte en
                                                contacto con nosotros, haz clic en Contacto y ayuda.
                                            </p>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center"
                                            style="background:#0f2847;padding:16px 40px;">
                                            <p style="margin:0;color:#6b85b0;font-size:11px;">
                                                © {sentAt.Year}
                                                <strong style="color:#c9a84c;">Artemis Banking</strong>.
                                                Todos los derechos reservados.
                                            </p>
                                            <p style="margin:4px 0 0;color:#6b85b0;font-size:11px;">
                                                Este es un mensaje automático, por favor no respondas.
                                            </p>
                                        </td>
                                    </tr>

                                </table>

                            </td></tr>
                        </table>

                    </body>
                </html>
                """;
        }
    }
}