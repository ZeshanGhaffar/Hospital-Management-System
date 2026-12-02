using Hospital.Shared.DTO;
using Hospital.Shared.Models;

namespace JwtAuth.Services.Interfaces;

public interface ISCMService
{
    Task<IEnumerable<PurchaseOrder>> GetAllPurchaseOrdersAsync();
    Task<PurchaseOrder?> GetPurchaseOrderByIdAsync(int id);
    Task<bool> CreatePurchaseOrderAsync(PurchaseOrder po);
    Task<bool> ReceivePurchaseOrderAsync(int poId, List<BatchReceiveDto> receivedBatches);
    Task<IEnumerable<InventoryBatch>> GetNearExpiryBatchesAsync(int daysThreshold = 90);
    Task<IEnumerable<InventoryItem>> GetLowStockItemsAsync();
    Task<IEnumerable<Supplier>> GetAllSuppliersAsync();
    Task<IEnumerable<InventoryItem>> GetAllInventoryItemsAsync();
}