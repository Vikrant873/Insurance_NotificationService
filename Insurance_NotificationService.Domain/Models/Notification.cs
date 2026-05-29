using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insurance_NotificationService.Domain.Models
{
  public class Notification
  {
    public int NotificationId { get; set; }

    public int CustomerId { get; set; }
    public string ToEmail { get; set; }
    public string NotificationType { get; set; }

    public string Subject { get; set; }
    public string Message { get; set; }
    public bool IsSent { get; set; }
    public string? ErrorMessage { get; set; }

    // Mandatory Fields
    public DateTime CreatedDt { get; set; } = DateTime.Now;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAt { get; set; } = null;
    public string? UpdatedBy { get; set; } = null;
    public DateTime? DeletedAt { get; set; } = null;
    public string? DeletedBy { get; set; } = null;
  }
}
