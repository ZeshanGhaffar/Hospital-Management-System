using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("NotificationTemplate")]
public class NotificationTemplate
{
    [Key] public int Id { get; set; }
    [Required][StringLength(100)] public string EventTrigger { get; set; } = string.Empty;
    [Required][StringLength(50)] public string Channel { get; set; } = "SMS";
    [Required][StringLength(150)] public string Title { get; set; } = string.Empty;
    [Required] public string TemplateContent { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}