using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net;

namespace OrphanageHome.Services;

public interface IEmailService
{
    Task<bool> SendVisitDecisionAsync(
        string toEmail, string toName, DateTime visitDateUtc, string status, string? purpose);
}

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<bool> SendVisitDecisionAsync(
        string toEmail, string toName, DateTime visitDateUtc, string status, string? purpose)
    {
        var approved = status == "Approved";
        var when = FormatLocal(visitDateUtc);
        var name = WebUtility.HtmlEncode(toName);
        var purposeLine = string.IsNullOrWhiteSpace(purpose)
            ? ""
            : $"<p><strong>Purpose:</strong> {WebUtility.HtmlEncode(purpose)}</p>";

        var subject = approved
            ? "Your visit request has been approved"
            : "Your visit request was not approved";

        var body = approved
            ? $"<p>Hello {name},</p>" +
              $"<p>Your visit to Orphanage Home has been approved.</p>" +
              $"<p><strong>When:</strong> {when}</p>{purposeLine}" +
              "<p>We look forward to seeing you.</p>"
            : $"<p>Hello {name},</p>" +
              $"<p>Thank you for your interest in visiting Orphanage Home. Unfortunately we are " +
              $"unable to approve your visit request for <strong>{when}</strong>.</p>{purposeLine}" +
              "<p>You are welcome to submit a new request for another date.</p>";

        body += "<p>Kind regards,<br />Orphanage Home</p>";

        return await SendAsync(toEmail, toName, subject, body);
    }

    private async Task<bool> SendAsync(string toEmail, string toName, string subject, string htmlBody)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_settings.Username, _settings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation("Email '{Subject}' sent to {To}", subject, toEmail);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not send email '{Subject}' to {To}", subject, toEmail);
            return false;
        }
    }

    private string FormatLocal(DateTime utc)
    {
        var asUtc = DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        const string format = "dddd, dd MMMM yyyy 'at' HH:mm";

        try
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(_settings.TimeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(asUtc, zone).ToString(format);
        }
        catch
        {
            return asUtc.ToString(format) + " UTC";
        }
    }
}