using Hospital.Shared.Models;

namespace JwtAuth.Services.Interfaces;

public interface IIPDService
{
    Task<IEnumerable<IPDAdmission>> GetAllAdmissionsAsync();
    Task<IPDAdmission?> GetAdmissionByIdAsync(int id);
    Task<bool> AdmitPatientAsync(IPDAdmission admission);
    Task<bool> UpdateChartAsync(IPDChart chart);
    Task<IEnumerable<IPDChart>> GetChartsByAdmissionIdAsync(int admissionId);
    Task<bool> DischargePatientAsync(int id, string dischargeSummary);
}