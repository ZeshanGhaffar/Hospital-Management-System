using Microsoft.EntityFrameworkCore;
using API.Hubs;
using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace JwtAuth.Services.Implementations;


    public class QueueService : IQueueService
    {
        private readonly HospitalManagementSContext _context;
        private readonly IHubContext<QueueHub> _hubContext;

        public QueueService(HospitalManagementSContext context, IHubContext<QueueHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

    public async Task<QueueToken> GenerateTokenAsync(int appointmentId, int doctorId, int patientId)
    {
        var today = DateTime.Today;
        var maxToken = await _context.QueueTokens
            .Where(q => q.DoctorId == doctorId && q.TokenDate == today)
            .MaxAsync(q => (int?)q.TokenNumber) ?? 0;

        var token = new QueueToken
        {
            AppointmentId = appointmentId,
            DoctorId = doctorId,
            PatientId = patientId,
            TokenNumber = maxToken + 1,
            TokenDate = today,
            Status = QueueStatus.Waiting
        };

        _context.QueueTokens.Add(token);
        await _context.SaveChangesAsync();

        await NotifyQueueChange(doctorId);
        return token;
    }

    public async Task<bool> UpdateVitalsAsync(VitalsEntryDto dto)
        {
            var token = await _context.QueueTokens.FindAsync(dto.TokenId);
            if (token == null) return false;

            token.BloodPressureSystolic = dto.BloodPressureSystolic;
            token.BloodPressureDiastolic = dto.BloodPressureDiastolic;
            token.PulseRate = dto.PulseRate;
            token.Temperature = dto.Temperature;
            token.Weight = dto.Weight;
            token.SpO2 = dto.SpO2;
            token.NurseNotes = dto.NurseNotes;

            await _context.SaveChangesAsync();
            await NotifyQueueChange(token.DoctorId);
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int tokenId, QueueStatus status)
        {
            var token = await _context.QueueTokens.FindAsync(tokenId);
            if (token == null) return false;

            token.Status = status;
            if (status == QueueStatus.InConsultation) token.CalledAt = DateTime.UtcNow;
            if (status == QueueStatus.Completed) token.CompletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await NotifyQueueChange(token.DoctorId);
            return true;
        }

    public async Task<List<QueueTokenDisplayDto>> GetDoctorQueueAsync(int doctorId, DateTime date)
    {
        // Join Query to get Patient and Doctor details
        return await (from q in _context.QueueTokens
                      where q.DoctorId == doctorId && q.TokenDate == date.Date
                      orderby q.TokenNumber
                      select new QueueTokenDisplayDto
                      {
                          TokenId = q.Id,
                          TokenNumber = q.TokenNumber,
                          Status = q.Status,
                          TokenDate = q.TokenDate
                      }).ToListAsync();
    }

    private async Task NotifyQueueChange(int doctorId)
        {
            await _hubContext.Clients.Group($"DoctorQueue_{doctorId}").SendAsync("QueueUpdated");
        }
    }

