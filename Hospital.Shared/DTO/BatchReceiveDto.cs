using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class BatchReceiveDto
{
    public int PurchaseItemId { get; set; }
    public int InventoryItemId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public int QuantityReceived { get; set; }
    public decimal UnitCost { get; set; }
}