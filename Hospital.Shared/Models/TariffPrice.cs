using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("TariffPrice")]
public class TariffPrice
{
    public int Id { get; set; }
    public string ItemType { get; set; } // Service, Investigation, Package
    public int ServiceOrInvestigationId { get; set; }
    public string PaymentCategory { get; set; } // SelfPay, Corporate, SehatCard
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; } = true;
}