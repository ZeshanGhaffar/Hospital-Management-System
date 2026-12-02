using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.Models;

public class MedicalPackageItem
{
    public int Id { get; set; }
    public int MedicalPackageId { get; set; }
    public string ItemType { get; set; }
    public int ServiceOrInvestigationId { get; set; }
    public string ItemName { get; set; }
    public int DefaultQuantity { get; set; }
    public decimal StandardRate { get; set; }
}
