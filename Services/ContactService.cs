using System.Net;
using System.Net.Mail;
using Portfolio.Models;

namespace Portfolio.Services;

public interface IContactService
{
    Task<bool> SendAsync(ContactForm form);
}

/// <summary>
/// Envía el mensaje del formulario por SMTP.
/// Configura Smtp__Host, Smtp__Port, Smtp__User, Smtp__Password, Smtp__From y Contact__ToEmail
/// (variables de entorno o appsettings). Sin configuración, el mensaje solo se registra en el log.
/// </summary>
public class ContactService(IConfiguration config, ILogger<ContactService> logger) : IContactService
{
    public async Task<bool> SendAsync(ContactForm form)
    {
        var host = config["Smtp:Host"];
        var to = config["Contact:ToEmail"];
        var from = config["Smtp:From"];

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(to) || string.IsNullOrWhiteSpace(from))
        {
            logger.LogWarning("SMTP sin configurar. Mensaje de {Email}", form.Email);
            return false;
        }

        try
        {
            var port = int.TryParse(config["Smtp:Port"], out var p) ? p : 587;
            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(config["Smtp:User"], config["Smtp:Password"])
            };

            using var message = new MailMessage(from, to)
            {
                Subject = $"[Portfolio] Mensaje de {form.Name}",
                Body = $"De: {form.Name} <{form.Email}>\n\n{form.Message}"
            };
            message.ReplyToList.Add(new MailAddress(form.Email, form.Name));

            await client.SendMailAsync(message);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error enviando el mensaje de contacto");
            return false;
        }
    }
}
