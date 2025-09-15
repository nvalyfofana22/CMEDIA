
using MailKit.Security;
using MimeKit.Text;
using MimeKit;
using MailKit.Net.Smtp;
using backcore.Models;
using Microsoft.EntityFrameworkCore;
using backcore.Context;

namespace backcore.Services.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly CouvMediatContext _context;

        public EmailService(IConfiguration configuration, CouvMediatContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public void SendEmail(string receiver_email, string subject, string body)
        {
            List<User> users = _context.Users.Where(_ => _.DeletedAt == null).Where(_ => _.isSuperviseur == true).OrderBy(_ => _.Name).ToList();

            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("Mail:Sender").Value));
            email.To.Add(MailboxAddress.Parse(receiver_email));
            foreach (User user in users)
            {
                email.Cc.Add(MailboxAddress.Parse(user.Email));
            }
           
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
                                                                                                        "<a href=\"http://c-media.fratmat.info\" style=\"text-decoration:none\" target=\"_blank\" data-saferedirecturl=\"http://c-media.fratmat.info\">" +
                                                                                                            "<img src=\"http://c-media.fratmat.info/assets/images/logo.png\" width=\"152\" height=\"34\" alt=\"\" style=\"text-decoration:none;vertical-align:baseline;font-size:0;border:0 none\">" +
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

            using var smtp = new SmtpClient();
            smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;
            smtp.Connect(_configuration.GetSection("Mail:Domain").Value, int.Parse(_configuration.GetSection("Mail:Port").Value), SecureSocketOptions.Auto);
            smtp.Authenticate(_configuration.GetSection("Mail:Sender").Value, _configuration.GetSection("Mail:Password").Value);
            smtp.Send(email);
            smtp.Disconnect(true);
        }
    }
}
