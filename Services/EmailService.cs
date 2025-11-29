using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace AuthAPI.Services
{
    public class EmailService : IEmailService
    {
        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var client = new SmtpClient("harsha@gmail.com")
            {
                Port = 587,
                EnableSsl = true,
                Credentials = new NetworkCredential(
                    "harshapavanteja@gmail.com",     // CHANGE THIS
                    "your-app-password"          // CHANGE THIS
                )
            };

            var message = new MailMessage
            {
                From = new MailAddress("harshapavanteja@gmail.com"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            message.To.Add(to);

            await client.SendMailAsync(message);
        }
    }
}
