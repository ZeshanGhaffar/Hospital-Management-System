using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

public class Invoice
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public int PatientId { get; set; }
    public int? AppointmentId { get; set; }
    public int? DoctorId { get; set; }

    public decimal ConsultationFee { get; set; }
    public decimal RegistrationFee { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal NetAmount { get; set; }
    public decimal PaidAmount { get; set; }

    // --- NEW FIELDS FOR ENTERPRISE HOSPITAL STANDARDS ---
    public decimal DueAmount { get; set; } = 0; // Partial payment tracking

    [StringLength(100)]
    public string? DiscountRemarks { get; set; } // Reason for discount (e.g. Staff, Panel)

    [StringLength(50)]
    public string PatientType { get; set; } = "OPD"; // OPD, IPD, Emergency, Walk-in

    [StringLength(100)]
    public string? TransactionReference { get; set; } // Card/Online approval/reference #
    // ----------------------------------------------------

    [StringLength(20)]
    public string PaymentStatus { get; set; } = "Paid"; // Paid, Partial, Unpaid, Refunded

    [StringLength(30)]
    public string PaymentMode { get; set; } = "Cash"; // Cash, Card, Online, Panel

    public bool IsRefunded { get; set; }

    [StringLength(250)]
    public string? RefundReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int CreatedBy { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(PatientId))]
    public virtual Patient? Patient { get; set; }

    [ForeignKey(nameof(DoctorId))]
    public virtual Doctor? Doctor { get; set; }

    public virtual ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
}