using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("Room")]
public class Room
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string RoomType { get; set; } = string.Empty;

    [Required]
    public int DepartmentId { get; set; }

    public bool IsAvailable { get; set; } = true;
    public bool IsActive { get; set; } = true;

    // Navigation Property
    public virtual Department? Department { get; set; }
}
