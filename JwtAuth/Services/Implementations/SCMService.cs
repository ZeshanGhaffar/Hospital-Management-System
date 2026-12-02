using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class SCMService : ISCMService
{
    private readonly HospitalManagementSContext _context;
    public SCMService(HospitalManagementSContext context) => _context = context;

    public async Task<IEnumerable<PurchaseOrder>> GetAllPurchaseOrdersAsync() =>
        await _context.PurchaseOrders
            .Include(p => p.Supplier)
            .Include(p => p.PurchaseOrderItems)
            .ThenInclude(i => i.InventoryItem)
            .OrderByDescending(p => p.OrderDate)
            .ToListAsync();

    public async Task<PurchaseOrder?> GetPurchaseOrderByIdAsync(int id) =>
        await _context.PurchaseOrders
            .Include(p => p.Supplier)
            .Include(p => p.PurchaseOrderItems)
            .ThenInclude(i => i.InventoryItem)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<bool> CreatePurchaseOrderAsync(PurchaseOrder po)
    {
        decimal total = 0;
        foreach (var item in po.PurchaseOrderItems)
        {
            total += item.QuantityOrdered * item.UnitPrice;
        }
        po.TotalAmount = total;
        po.Status = "Pending";

        _context.PurchaseOrders.Add(po);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> ReceivePurchaseOrderAsync(int poId, List<BatchReceiveDto> receivedBatches)
    {
        var po = await _context.PurchaseOrders
            .Include(p => p.PurchaseOrderItems)
            .FirstOrDefaultAsync(p => p.Id == poId);

        if (po == null || po.Status == "Received") return false;

        foreach (var rb in receivedBatches)
        {
            var poItem = po.PurchaseOrderItems.FirstOrDefault(i => i.Id == rb.PurchaseItemId);
            if (poItem != null)
            {
                poItem.QuantityReceived = rb.QuantityReceived;

                // 1. Create Inventory Batch
                var batch = new InventoryBatch
                {
                    InventoryItemId = rb.InventoryItemId,
                    BatchNumber = rb.BatchNumber,
                    ExpiryDate = rb.ExpiryDate,
                    Quantity = rb.QuantityReceived,
                    UnitCost = rb.UnitCost
                };
                _context.InventoryBatches.Add(batch);

                // 2. Update Item Total Stock
                var invItem = await _context.InventoryItems.FindAsync(rb.InventoryItemId);
                if (invItem != null)
                {
                    invItem.CurrentStock += rb.QuantityReceived;
                    _context.InventoryItems.Update(invItem);
                }
            }
        }

        po.Status = "Received";
        _context.PurchaseOrders.Update(po);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<InventoryBatch>> GetNearExpiryBatchesAsync(int daysThreshold = 90)
    {
        var targetDate = DateTime.Now.AddDays(daysThreshold);
        return await _context.InventoryBatches
            .Include(b => b.InventoryItem)
            .Where(b => b.ExpiryDate <= targetDate && b.Quantity > 0)
            .OrderBy(b => b.ExpiryDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<InventoryItem>> GetLowStockItemsAsync() =>
        await _context.InventoryItems
            .Where(i => i.CurrentStock <= i.MinimumStockLevel && i.IsActive)
            .ToListAsync();

    public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync() =>
    await _context.Suppliers.Where(s => s.IsActive).ToListAsync();

    public async Task<IEnumerable<InventoryItem>> GetAllInventoryItemsAsync() =>
        await _context.InventoryItems.Where(i => i.IsActive).ToListAsync();
}