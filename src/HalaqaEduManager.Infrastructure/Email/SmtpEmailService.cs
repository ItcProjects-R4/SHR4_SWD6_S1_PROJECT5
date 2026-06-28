using System;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace HalaqaEduManager.Infrastructure.Email;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IConfiguration configuration, ILogger<SmtpEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
    {
        var smtpServer = _configuration["EmailSettings:SmtpServer"] ?? "smtp-relay.brevo.com";
        var port = int.Parse(_configuration["EmailSettings:Port"] ?? "587");
        var senderName = _configuration["EmailSettings:SenderName"] ?? "HalaqaEduManager";
        var senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "noreply@example.com";
        var username = _configuration["EmailSettings:Username"] ?? "";
        var appPassword = _configuration["EmailSettings:AppPassword"] ?? Environment.GetEnvironmentVariable("EMAIL_APP_PASSWORD") ?? "";

        var emailMessage = new MimeMessage();
        emailMessage.From.Add(new MailboxAddress(senderName, senderEmail));
        emailMessage.To.Add(new MailboxAddress("", toEmail));
        emailMessage.Subject = subject;

        var builder = new BodyBuilder();
        if (isHtml)
        {
            builder.HtmlBody = body;
        }
        else
        {
            builder.TextBody = body;
        }
        emailMessage.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(smtpServer, port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(username, appPassword);
            await client.SendAsync(emailMessage);
            _logger.LogInformation("Email sent successfully to {ToEmail}", toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {ToEmail}", toEmail);
            throw;
        }
        finally
        {
            await client.DisconnectAsync(true);
        }
    }
}
