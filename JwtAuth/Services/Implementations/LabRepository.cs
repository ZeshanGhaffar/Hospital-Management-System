using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class LabRepository : ILabRepository
{
    private readonly HospitalManagementSContext _context;

    public LabRepository(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<List<LabOrderDTO>> GetLabQueueAsync()
    {
        return await (from o in _context.laborder
                      where o.IsActive
                      join pat in _context.patient on o.PatientId equals pat.Id into patGroup
                      from patient in patGroup.DefaultIfEmpty()
                      join doc in _context.doctor on o.DoctorId equals doc.Id into docGroup
                      from doctor in docGroup.DefaultIfEmpty()
                      orderby o.OrderDate descending
                      select new LabOrderDTO
                      {
                          Id = o.Id,
                          PrescriptionId = o.PrescriptionId,
                          PatientId = o.PatientId,
                          PatientName = patient != null && !string.IsNullOrEmpty(patient.PName) ? patient.PName : $"Patient #{o.PatientId}",
                          MRN = patient != null ? (patient.MRN ?? "") : "",
                          GenderAge = patient != null ? $"{(patient.Age.HasValue ? patient.Age.Value + "y" : "")} {(string.IsNullOrEmpty(patient.Gender) ? "" : "/ " + patient.Gender)}".Trim() : "",
                          DoctorName = doctor != null ? (doctor.Name.Trim().StartsWith("Dr", StringComparison.OrdinalIgnoreCase) ? doctor.Name.Trim() : $"Dr. {doctor.Name.Trim()}") : "On-Duty Medical Officer",
                          OrderDate = o.OrderDate,
                          OrderStatus = o.OrderStatus,
                          PaymentStatus = o.PaymentStatus,
                          TotalAmount = o.TotalAmount,
                          TestItems = _context.LabOrderDetails
                              .Where(d => d.LabOrderId == o.Id && d.IsActive)
                              .Select(d => new LabOrderDetailDTO
                              {
                                  Id = d.Id,
                                  LabOrderId = d.LabOrderId,
                                  TestName = d.TestName,
                                  TestCode = d.TestCode ?? "",
                                  ResultValue = d.ResultValue ?? "",
                                  ReferenceRange = d.ReferenceRange ?? "",
                                  Unit = d.Unit ?? "",
                                  Status = d.Status,
                                  Price = d.Price
                              }).ToList()
                      }).ToListAsync();
    }

    public async Task<LabOrderDTO?> GetLabOrderByIdAsync(int id)
    {
        var queue = await GetLabQueueAsync();
        return queue.FirstOrDefault(x => x.Id == id);
    }

    public async Task<bool> CreateOrderAsync(CreateLabOrderDTO dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = new LabOrder
            {
                PrescriptionId = dto.PrescriptionId,
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                VisitId = dto.VisitId,
                OrderStatus = "Pending",
                PaymentStatus = "Unpaid",
                TotalAmount = dto.TestItems.Sum(x => x.Price),
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.laborder.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in dto.TestItems)
            {
                _context.LabOrderDetails.Add(new LabOrderDetail
                {
                    LabOrderId = order.Id,
                    TestName = item.TestName,
                    TestCode = item.TestCode,
                    ReferenceRange = item.ReferenceRange,
                    Unit = item.Unit,
                    Price = item.Price,
                    Status = "Pending",
                    IsActive = true
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            return false;
        }
    }

    public async Task<bool> CollectSampleAsync(int orderId, string sampleType, int userId)
    {
        var order = await _context.laborder.FindAsync(orderId);
        if (order == null) return false;

        order.OrderStatus = "SampleCollected";
        order.SampleType = sampleType;
        order.SampleCollectedAt = DateTime.Now;
        order.SampleCollectedBy = userId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SaveTestResultsAsync(List<LabOrderDetailDTO> results, int userId)
    {
        if (results == null || !results.Any()) return false;

        int orderId = results.First().LabOrderId;

        foreach (var item in results)
        {
            var detail = await _context.LabOrderDetails.FindAsync(item.Id);
            if (detail != null)
            {
                detail.ResultValue = item.ResultValue;
                detail.ReferenceRange = item.ReferenceRange;
                detail.Unit = item.Unit;
                detail.Status = "Completed";
                detail.PerformedBy = userId;
                detail.CompletedAt = DateTime.Now;
            }
        }

        await _context.SaveChangesAsync();

        var allDetails = await _context.LabOrderDetails
            .Where(d => d.LabOrderId == orderId && d.IsActive)
            .ToListAsync();

        if (allDetails.All(d => d.Status == "Completed"))
        {
            var parentOrder = await _context.laborder.FindAsync(orderId);
            if (parentOrder != null) parentOrder.OrderStatus = "Completed";
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> CancelLabOrderAsync(int orderId, string reason)
    {
        var order = await _context.laborder.FindAsync(orderId);
        if (order == null) return false;

        order.OrderStatus = "Cancelled";
        order.IsActive = false;

        await _context.SaveChangesAsync();
        return true;
    }
}