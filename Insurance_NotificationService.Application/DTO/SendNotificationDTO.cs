using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insurance_NotificationService.Application.DTO
{
  public class SendNotificationDTO
  {

    public int CustomerId { get; set; }
    public string ToEmail { get; set; }
    public string NotificationType { get; set; }

    public string Subject { get; set; }
    public string Message { get; set; }


  }
}
