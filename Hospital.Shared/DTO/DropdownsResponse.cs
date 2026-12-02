using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class DropdownsResponse
{
    public List<DropdownItem> Patients { get; set; } = new();
    public List<DropdownItem> Doctors { get; set; } = new();
}

public class DropdownItem
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
}