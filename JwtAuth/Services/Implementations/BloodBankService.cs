using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.BloodBank;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class BloodBankService : IBloodBankService
{
    private readonly HospitalManagementSContext _context;

    public BloodBankService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<BloodBankDashboardVM> GetDashboardDataAsync()
    {
        var allGroups = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };

        var bags = await _context.Set<BloodBagInventory>()
            .AsNoTracking()
            .Where(b => b.IsActive)
            .Include(b => b.Donor)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        var stockCounts = allGroups.ToDictionary(
            g => g,
            g => bags.Count(b => b.BloodGroup == g && b.Status == "Available" && b.ExpiryDate > DateTime.Now)
        );

        var requests = await _context.Set<BloodIssueRequest>()
            .AsNoTracking()
            .Where(r => r.IsActive)
            .Include(r => r.Patient)
            .Include(r => r.RequestedByDoctor)
            .Include(r => r.AssignedBag)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new BloodIssueRequestVM
            {
                Id = r.Id,
                PatientId = r.PatientId,
                PatientName = r.Patient != null ? r.Patient.PName : "N/A",
                MRN = r.Patient != null ? r.Patient.MRN : null,
                RequestedByDoctorId = r.RequestedByDoctorId,
                DoctorName = r.RequestedByDoctor != null ? r.RequestedByDoctor.Name : "Unassigned",
                RequiredBloodGroup = r.RequiredBloodGroup,
                ComponentType = r.ComponentType,
                UnitsRequired = r.UnitsRequired,
                Priority = r.Priority,
                CrossMatchStatus = r.CrossMatchStatus,
                AssignedBagId = r.AssignedBagId,
                AssignedBagNumber = r.AssignedBag != null ? r.AssignedBag.BagNumber : "-",
                IssuedAt = r.IssuedAt,
                Remarks = r.Remarks,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        var donors = await _context.Set<BloodDonor>()
            .AsNoTracking()
            .Where(d => d.IsActive)
            .OrderByDescending(d => d.CreatedAt)
            .Select(d => new BloodDonorVM
            {
                Id = d.Id,
                DonorCode = d.DonorCode,
                FullName = d.FullName,
                CNIC = d.CNIC,
                PhoneNo = d.PhoneNo,
                BloodGroup = d.BloodGroup,
                Age = d.Age,
                Gender = d.Gender,
                LastDonationDate = d.LastDonationDate,
                IsEligible = d.IsEligible
            })
            .ToListAsync();

        return new BloodBankDashboardVM
        {
            AvailableUnitsByGroup = stockCounts,
            InventoryBags = bags.Select(b => new BloodBagVM
            {
                Id = b.Id,
                BagNumber = b.BagNumber,
                BloodGroup = b.BloodGroup,
                ComponentType = b.ComponentType,
                VolumeMl = b.VolumeMl,
                DonorId = b.DonorId,
                DonorName = b.Donor != null ? b.Donor.FullName : "Walk-in / External",
                CollectionDate = b.CollectionDate,
                ExpiryDate = b.ExpiryDate,
                Status = b.Status
            }).ToList(),
            IssueRequests = requests,
            Donors = donors
        };
    }

    public async Task<bool> RegisterDonorAsync(BloodDonorVM model, int userId)
    {
        var count = await _context.Set<BloodDonor>().CountAsync() + 1;
        var donor = new BloodDonor
        {
            DonorCode = $"DNR-{count:0000}",
            FullName = model.FullName,
            CNIC = model.CNIC,
            PhoneNo = model.PhoneNo,
            BloodGroup = model.BloodGroup,
            Age = model.Age,
            Gender = model.Gender,
            LastDonationDate = model.LastDonationDate ?? DateTime.Now,
            IsEligible = model.IsEligible,
            IsActive = true,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.Set<BloodDonor>().Add(donor);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AddBloodBagAsync(BloodBagVM model, int userId)
    {
        var bag = new BloodBagInventory
        {
            BagNumber = string.IsNullOrWhiteSpace(model.BagNumber)
                ? $"BAG-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(100, 999)}"
                : model.BagNumber.Trim(),
            BloodGroup = model.BloodGroup,
            ComponentType = model.ComponentType,
            VolumeMl = model.VolumeMl > 0 ? model.VolumeMl : 450,
            DonorId = model.DonorId,
            CollectionDate = model.CollectionDate,
            ExpiryDate = model.ExpiryDate,
            Status = "Available",
            IsActive = true,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        if (bag.DonorId.HasValue)
        {
            var donor = await _context.Set<BloodDonor>().FindAsync(bag.DonorId.Value);
            if (donor != null)
            {
                donor.LastDonationDate = bag.CollectionDate;
            }
        }

        _context.Set<BloodBagInventory>().Add(bag);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CreateIssueRequestAsync(BloodIssueRequestVM model, int userId)
    {
        var req = new BloodIssueRequest
        {
            PatientId = model.PatientId,
            RequestedByDoctorId = model.RequestedByDoctorId,
            RequiredBloodGroup = model.RequiredBloodGroup,
            ComponentType = model.ComponentType,
            UnitsRequired = model.UnitsRequired > 0 ? model.UnitsRequired : 1,
            Priority = model.Priority,
            CrossMatchStatus = "Pending",
            Remarks = model.Remarks,
            IsActive = true,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.Set<BloodIssueRequest>().Add(req);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string Message)> CrossMatchAndIssueBagAsync(int requestId, int bagId, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var req = await _context.Set<BloodIssueRequest>().FindAsync(requestId);
            var bag = await _context.Set<BloodBagInventory>().FindAsync(bagId);

            if (req == null || bag == null)
                return (false, "Request or Blood Bag not found.");

            if (bag.Status != "Available")
                return (false, $"Selected bag ({bag.BagNumber}) is not available.");

            if (!string.Equals(req.RequiredBloodGroup, bag.BloodGroup, StringComparison.OrdinalIgnoreCase))
                return (false, $"Blood group mismatch! Required: {req.RequiredBloodGroup}, Bag: {bag.BloodGroup}.");

            bag.Status = "Issued";
            req.AssignedBagId = bag.Id;
            req.CrossMatchStatus = "Issued";
            req.IssuedAt = DateTime.Now;
            req.CreatedBy = req.CreatedBy ?? userId;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, $"Blood bag {bag.BagNumber} cross-matched and issued successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return (false, $"Error issuing blood bag: {ex.Message}");
        }
    }
}