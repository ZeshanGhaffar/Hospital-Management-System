using Hospital.Shared.DTO;

namespace JwtAuth.Services.Interfaces;

public interface IPharmacyService
{
    Task<bool> AddStockAsync(AddStockDTO dto);
    Task<List<PharmacyInventoryDTO>> GetAvailableStockAsync();
    Task<List<PharmacyQueueViewModel>> GetPendingPrescriptionsAsync();
    Task<bool> DispenseMedicinesAndLinkChargeAsync(DispenseRequestDTO dto);
}