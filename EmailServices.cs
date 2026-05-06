using SendGrid;
using SendGrid.Helpers.Mail;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;

public class EmailSettings
{
    public string From { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}

public class EmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendWelcomeEmailAsync(string email, string verificationCode, string tempPassword)
    {
        var client = new SendGridClient(_settings.ApiKey);
        var from = new EmailAddress(_settings.From, "Skills Audit System");
        var to = new EmailAddress(email);
        var msg = MailHelper.CreateSingleEmail(from, to, "Welcome to Skills Audit - Your Login Details",
            "Temp password: " + tempPassword + "\nVerification Code: " + verificationCode + "\n\nChange your password after first login.",
            "<h2>Welcome!</h2><p>Temp password: <strong>" + tempPassword + "</strong></p><p>Verification Code: <strong>" + verificationCode + "</strong></p><p>Change your password after first login.</p>");

        var response = await client.SendEmailAsync(msg);
        if (response.StatusCode == System.Net.HttpStatusCode.Accepted || response.StatusCode == System.Net.HttpStatusCode.OK)
        {
            System.Diagnostics.Debug.WriteLine("Email sent via SendGrid to " + email);
        }
        else
        {
            var errorBody = await response.Body.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine("SendGrid error: " + response.StatusCode + " - " + errorBody);
            throw new Exception("Email send failed: " + response.StatusCode);
        }
    }
}