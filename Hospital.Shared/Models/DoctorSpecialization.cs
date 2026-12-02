using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Hospital.Shared.Models;

public class DoctorSpecialization
{
    public int DoctorId { get; set; }

    [JsonIgnore] // Circular reference breaker for System.Text.Json
    public virtual Doctor? Doctor { get; set; }

    public int SpecializationId { get; set; }
    public virtual Specialization? Specialization { get; set; }
}