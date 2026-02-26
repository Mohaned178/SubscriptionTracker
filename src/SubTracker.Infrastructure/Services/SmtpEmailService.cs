using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using SubTracker.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace SubTracker.Infrastructure.Services;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IConfiguration configuration, ILogger<SmtpEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var smtpServer = _configuration["EmailConfiguration:SmtpServer"];
        var port = int.Parse(_configuration["EmailConfiguration:Port"] ?? "587");
        var username = _configuration["EmailConfiguration:Username"];
        var password = _configuration["EmailConfiguration:Password"];
        var from = _configuration["EmailConfiguration:From"];

        if (string.IsNullOrEmpty(smtpServer) || string.IsNullOrEmpty(from))
        {

             throw new InvalidOperationException("Email configuration is missing.");
        }

        var client = new SmtpClient(smtpServer, port)
        {
            Credentials = new NetworkCredential(username, password),
            EnableSsl = true
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(from),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        mailMessage.To.Add(to);


        _logger.LogInformation("Sending email to {To} with subject {Subject}", to, subject);
        _logger.LogInformation("Body: {Body}", body);

        try 
        {
            await client.SendMailAsync(mailMessage);
            _logger.LogInformation("Email sent successfully.");
        }
        catch (Exception ex)
        {
             _logger.LogError(ex, "Failed to send email via SMTP. This is expected if 'StartTLS/SSL' is required but not supported by the server, or if credentials are invalid. The email content has already been logged above for testing purposes.");
        }
    }
}
