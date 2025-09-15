using backcore.Models;

namespace backcore.Services.EmailService
{
    public interface IEmailService
    {
        void SendEmail(string receiver_email, string subject, string body);
    }
}
