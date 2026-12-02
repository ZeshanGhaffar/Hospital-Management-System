using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("MedicalPackage")]
public class MedicalPackage
{
    public int Id { get; set; }
    public string PackageName { get; set; }
    public decimal TotalPackagePrice { get; set; }
    public List<MedicalPackageItem> PackageItems { get; set; } = new();
}