namespace Compartilhar.Services
{
    public interface IEmailSender
    {
        Task SendWelcomeEmailAsync(string toEmail, string name);
        Task SendPasswordResetEmailAsync(string toEmail, string name, string newPassword);
    }
}