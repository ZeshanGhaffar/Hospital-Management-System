using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class SendNotificationDto
{
    public string RecipientName { get; set; } = string.Empty;
    public string RecipientContact { get; set; } = string.Empty;
    public string NotificationType { get; set; } = "SMS"; // SMS or Email
    public string EventTrigger { get; set; } = string.Empty;
    public string? Subject { get; set; }
    public string CustomMessage { get; set; } = string.Empty;
}