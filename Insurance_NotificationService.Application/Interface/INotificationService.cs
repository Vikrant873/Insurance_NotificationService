using Insurance_NotificationService.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insurance_NotificationService.Application.Interface
{
  public interface INotificationService
  {
    Task SendNotificatione(SendNotificationDTO snDTO);
  }
}
