using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor;

public class MedicinePrintVM
{
    public string? MedicineName { get; set; }

    public string? GenericName { get; set; }

    public string? Strength { get; set; }

    public string? DosageForm { get; set; }

    public string? Route { get; set; }

    public string? Frequency { get; set; }

    public string? Duration { get; set; }

    public string? MedType { get; set; }

    public string? Instructions { get; set; }
}