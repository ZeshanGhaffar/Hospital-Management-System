using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO
{
    public class UpdateAppointmentStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }
}
