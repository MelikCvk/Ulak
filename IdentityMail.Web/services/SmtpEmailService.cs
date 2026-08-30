using System.Net;
using System.Net.Mail;

namespace IdentityMail.Web.Services;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;
    private readonly IHostEnvironment _environment;

    public SmtpEmailService(IConfiguration configuration, ILogger<SmtpEmailService> logger, IHostEnvironment environment)
    {
        _configuration = configuration;
        _logger = logger;
        _environment = environment;
    }

    public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
    {
        if (_environment.IsDevelopment())
        {
            // Local SMTP credentials are a placeholder in this environment, so mirror every
            // outgoing email to the console for local testing (confirmation/reset links, etc).
            _logger.LogInformation("[DEV E-POSTA] Alıcı: {ToEmail} | Konu: {Subject}\n{Body}", toEmail, subject, body);
        }

        try
        {
            var smtpServer = _configuration["EmailSettings:SmtpServer"] ?? "smtp.gmail.com";
            var port = int.Parse(_configuration["EmailSettings:Port"] ?? "587");
            var senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "noreply@ulak.com";
            var senderPassword = _configuration["EmailSettings:Password"] ?? "";
            var senderName = _configuration["EmailSettings:SenderName"] ?? "Ulak";

            using var client = new SmtpClient(smtpServer, port)
            {
                Credentials = new NetworkCredential(senderEmail, senderPassword),
                EnableSsl = true
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, senderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };

            mailMessage.To.Add(toEmail);
            await client.SendMailAsync(mailMessage);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "E-posta gönderilirken hata oluştu: {Email}", toEmail);
            return false;
        }
    }
}
