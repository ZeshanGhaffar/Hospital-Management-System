using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("StaffPayrolls")]
public class StaffPayroll
{
    [Key]
    public int Id { get; set; }
    public int StaffId { get; set; }
    public int Month { get; set; } // e.g., 11 for November
    public int Year { get; set; }  // e.g., 2026
    public decimal BasicSalary { get; set; }
    public decimal Allowances { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetSalary { get; set; }
    public string PaymentStatus { get; set; } = "Unpaid"; // Unpaid, Paid
    public DateTime GeneratedAt { get; set; } = DateTime.Now;
}