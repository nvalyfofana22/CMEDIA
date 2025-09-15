
namespace frontcore.Services.EmailService
{
    public interface IEmailService
    {
        void SendEmail(string receiver_email, string subject, string body);
        Task SendResetPasswordEmail(string? email, string resetLink);
    }
}
