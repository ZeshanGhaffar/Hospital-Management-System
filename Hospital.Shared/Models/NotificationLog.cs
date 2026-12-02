using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("NotificationLog")]
public class NotificationLog
{
    [Key] public int Id { get; set; }
    [StringLength(150)] public string? RecipientName { get; set; }
    [Required][StringLength(100)] public string RecipientContact { get; set; } = string.Empty;
    [Required][StringLength(50)] public string NotificationType { get; set; } = "SMS"; // SMS, Email
    [Required][StringLength(100)] public string EventTrigger { get; set; } = string.Empty;
    [StringLength(250)] public string? Subject { get; set; }
    [Required] public string MessageBody { get; set; } = string.Empty;
    [StringLength(50)] public string Status { get; set; } = "Sent";
    public DateTime SentDate { get; set; } = DateTime.Now;
}