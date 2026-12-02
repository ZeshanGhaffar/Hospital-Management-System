using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Insurance;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class InsuranceTpaService : IInsuranceTpaService
{
    private readonly HospitalManagementSContext _context;

    public InsuranceTpaService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<InsuranceDashboardVM> GetDashboardAsync()
    {
        var panels = await _context.Set<InsurancePanel>()
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.PanelName)
            .Select(p => new InsurancePanelVM
            {
                Id = p.Id,
                PanelCode = p.PanelCode,
                PanelName = p.PanelName,
                PanelType = p.PanelType,
                ContactPerson = p.ContactPerson,
                PhoneNo = p.PhoneNo,
                Email = p.Email,
                DefaultCoveragePercent = p.DefaultCoveragePercent,
                MaxClaimLimit = p.MaxClaimLimit,
                IsActive = p.IsActive
            })
            .ToListAsync();

        var policies = await _context.Set<PatientPolicy>()
            .AsNoTracking()
            .Where(pp => pp.IsActive)
            .Include(pp => pp.Patient)
            .Include(pp => pp.Panel)
            .OrderByDescending(pp => pp.CreatedAt)
            .Select(pp => new PatientPolicyVM
            {
                Id = pp.Id,
                PatientId = pp.PatientId,
                PatientName = pp.Patient != null ? pp.Patient.PName : "N/A",
                MRN = pp.Patient != null ? pp.Patient.MRN : null,
                PanelId = pp.PanelId,
                PanelName = pp.Panel != null ? pp.Panel.PanelName : "N/A",
                PolicyNumber = pp.PolicyNumber,
                CardNumber = pp.CardNumber,
                EmployeeOrMemberId = pp.EmployeeOrMemberId,
                CoveragePercent = pp.CoveragePercent,
                AvailableLimit = pp.AvailableLimit,
                ValidFrom = pp.ValidFrom,
                ValidTo = pp.ValidTo,
                VerificationStatus = pp.VerificationStatus,
                VerifiedAt = pp.VerifiedAt
            })
            .ToListAsync();

        var claims = await _context.Set<InsuranceClaim>()
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Include(c => c.Patient)
            .Include(c => c.Panel)
            .Include(c => c.PatientPolicy)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new InsuranceClaimVM
            {
                Id = c.Id,
                ClaimNumber = c.ClaimNumber,
                PatientPolicyId = c.PatientPolicyId,
                PolicyNumber = c.PatientPolicy != null ? c.PatientPolicy.PolicyNumber : null,
                CardNumber = c.PatientPolicy != null ? c.PatientPolicy.CardNumber : null,
                PatientId = c.PatientId,
                PatientName = c.Patient != null ? c.Patient.PName : "N/A",
                MRN = c.Patient != null ? c.Patient.MRN : null,
                PanelId = c.PanelId,
                PanelName = c.Panel != null ? c.Panel.PanelName : "N/A",
                TreatmentType = c.TreatmentType,
                DiagnosisOrProcedure = c.DiagnosisOrProcedure,
                EstimatedOrBilledAmount = c.EstimatedOrBilledAmount,
                ApprovedAmount = c.ApprovedAmount,
                PatientCopayAmount = c.PatientCopayAmount,
                Stage = c.Stage,
                PanelRemarks = c.PanelRemarks,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return new InsuranceDashboardVM
        {
            TotalPanels = panels.Count,
            VerifiedPoliciesCount = policies.Count(p => p.VerificationStatus == "Verified"),
            PendingPreAuthCount = claims.Count(c => c.Stage == "PreAuthRequested"),
            TotalApprovedAmount = claims
                .Where(c => c.Stage == "PreAuthApproved" || c.Stage == "Settled")
                .Sum(c => c.ApprovedAmount),
            Panels = panels,
            Policies = policies,
            Claims = claims
        };
    }

    public async Task<bool> CreatePanelAsync(InsurancePanelVM model, int userId)
    {
        var count = await _context.Set<InsurancePanel>().CountAsync() + 1;
        var prefix = model.PanelType == "Corporate" ? "CORP" : (model.PanelType == "TPA" ? "TPA" : "INS");

        var panel = new InsurancePanel
        {
            PanelCode = string.IsNullOrWhiteSpace(model.PanelCode) ? $"{prefix}-{count:000}" : model.PanelCode.Trim(),
            PanelName = model.PanelName.Trim(),
            PanelType = model.PanelType,
            ContactPerson = model.ContactPerson,
            PhoneNo = model.PhoneNo,
            Email = model.Email,
            DefaultCoveragePercent = model.DefaultCoveragePercent,
            MaxClaimLimit = model.MaxClaimLimit,
            IsActive = true,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.Set<InsurancePanel>().Add(panel);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EnrollPolicyAsync(PatientPolicyVM model, int userId)
    {
        var panel = await _context.Set<InsurancePanel>().FindAsync(model.PanelId);
        if (panel == null) return false;

        var policy = new PatientPolicy
        {
            PatientId = model.PatientId,
            PanelId = model.PanelId,
            PolicyNumber = model.PolicyNumber.Trim(),
            CardNumber = model.CardNumber.Trim(),
            EmployeeOrMemberId = model.EmployeeOrMemberId,
            CoveragePercent = model.CoveragePercent > 0 ? model.CoveragePercent : panel.DefaultCoveragePercent,
            AvailableLimit = model.AvailableLimit > 0 ? model.AvailableLimit : panel.MaxClaimLimit,
            ValidFrom = model.ValidFrom,
            ValidTo = model.ValidTo,
            VerificationStatus = "Pending",
            IsActive = true,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.Set<PatientPolicy>().Add(policy);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string Message)> VerifyPolicyAsync(int policyId, string status, int userId)
    {
        var policy = await _context.Set<PatientPolicy>().FindAsync(policyId);
        if (policy == null) return (false, "Policy not found.");

        if (status == "Verified" && policy.ValidTo.Date < DateTime.Today)
            return (false, "Cannot verify an expired policy.");

        policy.VerificationStatus = status;
        policy.VerifiedAt = status == "Verified" ? DateTime.Now : null;
        policy.CreatedBy = policy.CreatedBy ?? userId;

        await _context.SaveChangesAsync();
        return (true, $"Policy {policy.PolicyNumber} marked as {status}.");
    }

    public async Task<(bool Success, string Message)> CreatePreAuthClaimAsync(InsuranceClaimVM model, int userId)
    {
        var policy = await _context.Set<PatientPolicy>().FindAsync(model.PatientPolicyId);
        if (policy == null) return (false, "Selected policy not found.");

        if (policy.VerificationStatus != "Verified")
            return (false, "Policy must be Verified before submitting Pre-Authorization.");

        if (policy.ValidTo.Date < DateTime.Today)
            return (false, "Policy validity has expired.");

        if (model.EstimatedOrBilledAmount <= 0)
            return (false, "Estimated/Billed amount must be greater than zero.");

        if (model.EstimatedOrBilledAmount > policy.AvailableLimit)
            return (false, $"Amount exceeds available policy limit ({policy.AvailableLimit:N2}).");

        var expectedApproval = Math.Round(model.EstimatedOrBilledAmount * (policy.CoveragePercent / 100m), 2);
        var copay = Math.Max(0m, model.EstimatedOrBilledAmount - expectedApproval);

        var claim = new InsuranceClaim
        {
            ClaimNumber = $"CLM-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(100, 999)}",
            PatientPolicyId = policy.Id,
            PatientId = policy.PatientId,
            PanelId = policy.PanelId,
            TreatmentType = model.TreatmentType,
            DiagnosisOrProcedure = model.DiagnosisOrProcedure.Trim(),
            EstimatedOrBilledAmount = model.EstimatedOrBilledAmount,
            ApprovedAmount = expectedApproval,
            PatientCopayAmount = copay,
            Stage = "PreAuthRequested",
            IsActive = true,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.Set<InsuranceClaim>().Add(claim);
        await _context.SaveChangesAsync();
        return (true, $"Pre-Auth claim {claim.ClaimNumber} submitted.");
    }

    public async Task<(bool Success, string Message)> ProcessClaimDecisionAsync(int claimId, string decision, decimal approvedAmount, string? remarks, int userId)
    {
        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var claim = await _context.Set<InsuranceClaim>().FindAsync(claimId);
            if (claim == null) return (false, "Claim not found.");

            var policy = await _context.Set<PatientPolicy>().FindAsync(claim.PatientPolicyId);
            if (policy == null) return (false, "Associated policy not found.");

            if (decision == "Rejected")
            {
                claim.Stage = "Rejected";
                claim.ApprovedAmount = 0m;
                claim.PatientCopayAmount = claim.EstimatedOrBilledAmount;
                claim.PanelRemarks = remarks;
                claim.ActionedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return (true, $"Claim {claim.ClaimNumber} rejected.");
            }

            if (approvedAmount < 0 || approvedAmount > claim.EstimatedOrBilledAmount)
                return (false, "Approved amount cannot be negative or exceed billed amount.");

            // Deduct previously approved amount if re-processing
            if (claim.Stage == "PreAuthApproved" || claim.Stage == "Settled")
            {
                policy.AvailableLimit += claim.ApprovedAmount;
            }

            if (approvedAmount > policy.AvailableLimit)
                return (false, $"Approved amount exceeds remaining policy limit ({policy.AvailableLimit:N2}).");

            policy.AvailableLimit -= approvedAmount;
            claim.ApprovedAmount = approvedAmount;
            claim.PatientCopayAmount = Math.Max(0m, claim.EstimatedOrBilledAmount - approvedAmount);
            claim.PanelRemarks = remarks;
            claim.Stage = decision == "Settled" ? "Settled" : "PreAuthApproved";
            claim.ActionedAt = DateTime.Now;
            claim.CreatedBy = claim.CreatedBy ?? userId;

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, $"Claim {claim.ClaimNumber} updated to {claim.Stage}.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return (false, $"Error processing claim: {ex.Message}");
        }
    }
}