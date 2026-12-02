using Hospital.Shared.DTO;

namespace JwtAuth.Services.Interfaces;

public interface ILabRepository
{
    Task<List<LabOrderDTO>> GetLabQueueAsync();
    Task<LabOrderDTO?> GetLabOrderByIdAsync(int id);
    Task<bool> CreateOrderAsync(CreateLabOrderDTO dto);
    Task<bool> CollectSampleAsync(int orderId, string sampleType, int userId);
    Task<bool> SaveTestResultsAsync(List<LabOrderDetailDTO> results, int userId);
    Task<bool> CancelLabOrderAsync(int orderId, string reason);
}