using Microsoft.Extensions.Options;
using MimeKit;
using NimblePros.SampleToDo.Core.Interfaces;

namespace NimblePros.SampleToDo.Infrastructure.Email;

public class MimeKitEmailSender(ILogger<MimeKitEmailSender> logger,
  IOptions<MailserverConfiguration> mailserverOptions) : IEmailSender
{
  private readonly ILogger<MimeKitEmailSender> _logger = logger;
  private readonly MailserverConfiguration _mailserverConfiguration = mailserverOptions.Value!;

  public async Task SendEmailAsync(string to, string from, string subject, string body)
  {
    _logger.LogWarning("Sending email to {to} from {from} with subject {subject} using {type}.", to, from, subject, GetType().FullName);

    try
    {

    using var client = new MailKit.Net.Smtp.SmtpClient();
    await client.ConnectAsync(_mailserverConfiguration.Hostname,
      _mailserverConfiguration.Port, false);
    using var message = new MimeMessage();
    message.From.Add(new MailboxAddress(from, from));
    message.To.Add(new MailboxAddress(to, to));
    message.Subject = subject;
    message.Body = new TextPart("plain") { Text = body };

    await client.SendAsync(new MailKit.SendRequest(message));

    await client.DisconnectAsync(true,
      new CancellationToken(canceled: true));
    }
    catch (Exception ex)
    {
      _logger.LogWarning("Run Papercut docker image: ");
      _logger.LogWarning("docker run --name=papercut -p 25:25 -p 37408:37408 jijiechen/papercut:latest");
      _logger.LogError(ex, "Error sending email");
      throw;
    }
  }
}
