using Insurance_NotificationService.Application.DTO;
using Insurance_NotificationService.Application.Interface;
using Insurance_NotificationService.Domain.Models;
using Insurance_NotificationService.Infrastructure.Data;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insurance_NotificationService.Infrastructure.Services
{
  public class NotificationService : INotificationService
  {
    ApplicationDbContext db;
    private readonly IConfiguration configuration;

    public NotificationService(ApplicationDbContext db, IConfiguration configuration)
    {
      this.db = db;
      this.configuration = configuration;
    }

    

    public async Task sentEmail(string toEmail, string message, string subject)
    {
      // blank template
      var email = new MimeMessage();

      // create mail
      email.From.Add(MailboxAddress.Parse(configuration["Emailsettings:Email"]));
      email.To.Add(MailboxAddress.Parse(toEmail));
      email.Subject = subject;
      email.Body = new TextPart("html")
      {
        Text = message
      };

      //  create object for smtp
      using var smtp = new SmtpClient();

      // connect to smtp to send mail 
      await smtp.ConnectAsync(
        configuration["Emailsettings:Host"],
        int.Parse(configuration["EmailSettings:Port"]),
        MailKit.Security.SecureSocketOptions.StartTls
        );

      // Authentication who sent email
      await smtp.AuthenticateAsync(
        configuration["Emailsettings:Email"],
        configuration["Emailsettings:Password"]
        );

      await smtp.SendAsync(email);
      await smtp.DisconnectAsync(true);
    }

    // send notification
    public async Task SendNotificatione(SendNotificationDTO snDTO)
    {
      var notification = new Notification
      {
        CustomerId = snDTO.CustomerId,
        Subject = snDTO.Subject,
        ToEmail = snDTO.ToEmail,
        NotificationType = snDTO.NotificationType,
        Message = snDTO.Message
      };

      try
      {
        await sentEmail(snDTO.ToEmail, snDTO.Message, snDTO.Subject);

        notification.IsSent = true;
      }
      catch (Exception ex)
      {
        notification.IsSent = false;
        notification.ErrorMessage = ex.Message;
      }

      await db.AddAsync(notification);
      await db.SaveChangesAsync();

    }

  }
}
