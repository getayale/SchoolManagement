using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(
        string to,
        string subject,
        string htmlBody)
    {
        var host =
            _configuration["Email:Host"]
            ?? throw new InvalidOperationException(
                "Email host is not configured.");

        var port =
            _configuration.GetValue<int>(
                "Email:Port");

        var username =
            _configuration["Email:Username"]
            ?? throw new InvalidOperationException(
                "Email username is not configured.");

        var password =
            _configuration["Email:Password"]
            ?? throw new InvalidOperationException(
                "Email password is not configured.");

        var from =
            _configuration["Email:From"]
            ?? username;

        var message = new MimeMessage();

        message.From.Add(
            new MailboxAddress(
                "XYZ School Management",
                from));

        message.To.Add(
            MailboxAddress.Parse(to));

        message.Subject = subject;

        message.Body =
            new BodyBuilder
            {
                HtmlBody = htmlBody
            }.ToMessageBody();

        using var smtp = new SmtpClient();

        // Gmail SMTP over SSL
        await smtp.ConnectAsync(
            host,
            port,
            SecureSocketOptions.SslOnConnect);

        await smtp.AuthenticateAsync(
            username,
            password);

        await smtp.SendAsync(message);

        await smtp.DisconnectAsync(true);
    }
}