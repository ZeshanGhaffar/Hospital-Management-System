using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor;

public class InvestigationPrintVM
{
    public int Id { get; set; }

    public string InvestigationName { get; set; } = "";

    public string? Notes { get; set; }
}
