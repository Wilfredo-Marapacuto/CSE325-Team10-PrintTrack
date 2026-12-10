using MailKit;
using System.Text.Encodings.Web;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using MimeKit;
using PrintTrack.Data;

namespace PrintTrack.Services;

public sealed class GmailEmailSender(IConfiguration configuration)
    : IEmailSender<ApplicationUser>
{
    public Task SendConfirmationLinkAsync(
        ApplicationUser user, string email, string confirmationLink) =>
        SendAsync(email, "Confirm your PrintTrack account",
            $"<p>Confirm your account by selecting the link below.</p>" +
            $"<p><a href=\"{HtmlEncoder.Default.Encode(confirmationLink)}\">" +
            "Confirm account</a></p>");

    public Task SendPasswordResetLinkAsync(
        ApplicationUser user, string email, string resetLink) =>
        SendAsync(email, "Reset your PrintTrack password",
            $"<p><a href=\"{HtmlEncoder.Default.Encode(resetLink)}\">" +
            "Reset password</a></p>");

    public Task SendPasswordResetCodeAsync(
        ApplicationUser user, string email, string resetCode) =>
        SendAsync(email, "PrintTrack password reset code",
            $"<p>Your reset code is: " +
            $"<strong>{HtmlEncoder.Default.Encode(resetCode)}</strong></p>");

    private async Task SendAsync(string recipient, string subject, string html)
    {
        var address = configuration["Email:Address"];
        var password = configuration["Email:AppPassword"];

        if (string.IsNullOrWhiteSpace(address) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Email sender configuration is missing.");
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("PrintTrack", address));
        message.To.Add(MailboxAddress.Parse(recipient));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = html }.ToMessageBody();

        // Require encrypted SMTP and use credentials from configuration.
        using var client = new SmtpClient();
        client.Timeout = 30000;

        await client.ConnectAsync(
            "smtp.gmail.com", 587, SecureSocketOptions.StartTls);

        await client.AuthenticateAsync(
            address, password.Replace(" ", ""));

        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
