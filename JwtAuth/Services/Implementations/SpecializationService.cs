using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Specialization;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations
{
    public class SpecializationService : ISpecializationService
    {
        private readonly HospitalManagementSContext _context;

        public SpecializationService(HospitalManagementSContext context)
        {
            _context = context;
        }

        public async Task<List<SpecializationListVM>> GetAllAsync()
        {
            return await _context.specialization.Where(s => s.IsActive == true)
                .Select(s => new SpecializationListVM
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    IsActive = s.IsActive,
                    IsDeleted = s.IsDeleted,
                    DoctorCount = _context.doctor.Count(d => d.SpecializationId == s.Id)
                })
                .ToListAsync();
        }

        public async Task<SpecializationDetailsVM> GetByIdAsync(int id)
        {
            var spec = await _context.specialization
                .FirstOrDefaultAsync(s => s.Id == id);

            if (spec == null)
                throw new Exception("Specialization not found.");

            var doctors = await _context.doctor
                .Where(d => d.SpecializationId == id)
                .Select(d => new DoctorBasicVM
                {
                    Id = d.Id,
                    Name = d.Name,
                    IsActive = d.IsActive
                })
                .ToListAsync();

            return new SpecializationDetailsVM
            {
                Spec = new SpecializationListVM
                {
                    Id = spec.Id,
                    Name = spec.Name,
                    Description = spec.Description,
                    IsActive = spec.IsActive,
                    DoctorCount = doctors.Count
                },
                Doctors = doctors
            };
        }

        public async Task<Specialization> CreateAsync(Specialization spec)
        {
            spec.CreatedAt = DateTime.Now;
            spec.UpdatedAt = DateTime.Now;
            spec.CreatedBy = 1;
            spec.UpdatedBy = 1;
            spec.IsActive = true;

            _context.specialization.Add(spec);
            await _context.SaveChangesAsync();
            return spec;
        }

        public async Task<Specialization?> UpdateAsync(int id, Specialization spec)
        {
            var existing = await _context.specialization.FindAsync(id);
            if (existing == null) return null;

            existing.Name = spec.Name;
            existing.Description = spec.Description;
            existing.IsActive = spec.IsActive;
            existing.UpdatedAt = DateTime.Now;
            existing.UpdatedBy = 1;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var spec = await _context.specialization.FindAsync(id);
            if (spec == null) 
                return false;

            spec.IsActive = false;
            spec.UpdatedAt = DateTime.Now;
            spec.UpdatedBy = 1;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
