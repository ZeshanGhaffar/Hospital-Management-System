using Hospital.Shared.DTO;
using Hospital.Shared.Models;

namespace JwtAuth.Services.Interfaces;

public interface IQueueService
{
    Task<QueueToken> GenerateTokenAsync(int appointmentId, int doctorId, int patientId);
    Task<bool> UpdateVitalsAsync(VitalsEntryDto dto);
    Task<bool> UpdateStatusAsync(int tokenId, QueueStatus status);
    Task<List<QueueTokenDisplayDto>> GetDoctorQueueAsync(int doctorId, DateTime date);
}