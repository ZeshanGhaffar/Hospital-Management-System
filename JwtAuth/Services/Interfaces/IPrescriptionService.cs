using Hospital.Shared.DTO;

namespace JwtAuth.Services.Interfaces;

public interface IPrescriptionService
{
    Task<bool> SavePrescriptionAndLinkChargesAsync(PrescriptionDTO dto);
}
