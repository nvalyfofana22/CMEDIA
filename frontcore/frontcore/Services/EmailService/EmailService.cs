
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using System.Net.Mail;
using System.Net;

namespace frontcore.Services.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendEmail(string receiver_email, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("Mail:Sender").Value));
            email.To.Add(MailboxAddress.Parse(receiver_email));
            email.Subject = subject;
            email.Body = new TextPart(TextFormat.Html)
            {
                Text = "<!DOCTYPE html>" +
                        "<html>" +
                            "<head>" +
                                "<title> COUVERTURE MEDIATIQUE NOTIFICATION </title>" +
                            "</head>" +
                            "<body bgcolor=\"#f5f7fb\">" +
                                "<div style=\"font-size:15px;\">" +
                                    "<center>" +
                                        "<table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" bgcolor=\"#f5f7fb\">" +
                                            "<tbody>" +
                                                "<tr>" +
                                                    "<td align=\"center\" valign=\"top\">" +
                                                        "<table cellspacing=\"0\" cellpadding=\"0\" style=\"border-collapse:collapse;width:100%;max-width:640px;text-align:left\">" +
                                                            "<tbody>" +
                                                                "<tr>" +
                                                                    "<td style=\"padding:8px\">" +
                                                                        "<table cellpadding=\"0\" cellspacing=\"0\" style=\"width:100%\">" +
                                                                            "<tbody>" +
                                                                                "<tr>" +
                                                                                    "<td style=\"padding-top:24px;padding-bottom:24px\">" +
                                                                                        "<table cellspacing=\"0\" cellpadding=\"0\" style=\"width:100%\">" +
                                                                                            "<tbody>" +
                                                                                                "<tr>" +
                                                                                                    "<td>" +
                                                                                                        "<a href=\"http://cmedia.fratmat.info\" style=\"text-decoration:none\" target=\"_blank\" data-saferedirecturl=\"http://cmedia.fratmat.info\">" +
                                                                                                            "<img src=\"http://cmedia.fratmat.info/assets/images/logo.png\" width=\"152\" height=\"34\" alt=\"\" style=\"text-decoration:none;vertical-align:baseline;font-size:0;border:0 none\">" +
                                                                                                        "</a>" +
                                                                                                    "</td>" +
                                                                                                "</tr>" +
                                                                                            "</tbody>" +
                                                                                        "</table>" +
                                                                                    "</td>" +
                                                                                "</tr>" +
                                                                            "</tbody>" +
                                                                        "</table>" +
                                                                        "<div>" +
                                                                            "<table cellpadding=\"0\" cellspacing=\"0\" style=\"border-collapse:collapse;width:100%;border-radius:3px;border:1px solid #f0f0f0\" bgcolor=\"#ffffff\">" +
                                                                                "<tbody>" +
                                                                                    "<tr>" +
                                                                                        "<td>" +
                                                                                            "<table cellpadding=\"0\" cellspacing=\"0\" style=\"border-collapse:collapse;width:100%\">" +
                                                                                                "<tbody>" +
                                                                                                    "<tr>" +
                                                                                                        "<td style=\"padding:40px 48px\" align=\"center\">" +
                                                                                                            "<p style=\"font-weight:300;font-size:28px;line-height:130%;margin:0 0 .5em\">" +
                                                                                                                subject +
                                                                                                            "</p>" +
                                                                                                            "<p style=\"margin:0 0 1em\">" +
                                                                                                                body +
                                                                                                            "</p>" +
                                                                                                        "</td>" +
                                                                                                    "</tr>" +
                                                                                                "</tbody>" +
                                                                                            "</table>" +
                                                                                        "</td>" +
                                                                                    "</tr>" +
                                                                                "</tbody>" +
                                                                            "</table>" +
                                                                        "</div>" +
                                                                    "</td>" +
                                                                "</tr>" +
                                                            "</tbody>" +
                                                        "</table>" +
                                                    "</td>" +
                                                "</tr>" +
                                            "</tbody>" +
                                        "</table>" +
                                    "</center>" +
                                "</div>" +
                            "</body>" +
                        "</html>"
            };

            using var smtp = new MailKit.Net.Smtp.SmtpClient();
            smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;
            smtp.Connect(_configuration.GetSection("Mail:Domain").Value, int.Parse(_configuration.GetSection("Mail:Port").Value), SecureSocketOptions.Auto);
            smtp.Authenticate(_configuration.GetSection("Mail:Sender").Value, _configuration.GetSection("Mail:Password").Value);
            smtp.Send(email);
            smtp.Disconnect(true);
        }

        public async Task SendResetPasswordEmail(string? email, string resetLink)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required");

            var message = new MimeMessage();
            //message.From.Add(new MailboxAddress("Support", _configuration["Smtp:From"]));
            message.From.Add(new MailboxAddress("Support", _configuration["Mail:Sender"]));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = "Réinitialisation de votre mot de passe";

            var bodyText = $"Bonjour,\n\n" +
                           $"Voici le lien pour réinitialiser votre mot de passe :\n\n" +
                           $"{resetLink}\n\n" +
                           $"Ce lien est valable pendant 1 heure.\n\n" +
                           $"Cordialement,\n" +
                           $"L’équipe support.";

            message.Body = new TextPart("plain")
            {
                Text = bodyText
            };


            using var smtp = new MailKit.Net.Smtp.SmtpClient();
            smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;
            smtp.Connect(_configuration.GetSection("Mail:Domain").Value, int.Parse(_configuration.GetSection("Mail:Port").Value), SecureSocketOptions.Auto);
            smtp.Authenticate(_configuration.GetSection("Mail:Sender").Value, _configuration.GetSection("Mail:Password").Value);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

    }
}
