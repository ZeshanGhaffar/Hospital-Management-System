using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.User;

public class ActivityLogVM
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty;
    public string? EntityName { get; set; }
    public DateTime Timestamp { get; set; }
}