using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.User;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class ActivityLogService : IActivityLogService
{
    private readonly HospitalManagementSContext _context;

    public ActivityLogService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task LogAsync(int userId, string actionType, string entityName)
    {
        var log = new UserActivityLog
        {
            UserId = userId,
            ActionType = actionType,
            EntityName = entityName,
            Timestamp = DateTime.Now,
            CreatedAt = DateTime.Now
        };

        _context.userActivityLog.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task<List<ActivityLogVM>> GetAllAsync()
    {
        var logs = await _context.userActivityLog
            .OrderByDescending(l => l.Timestamp)
            .Take(200)   // Latest 200 — performance ke liye
            .ToListAsync();

        var result = new List<ActivityLogVM>();

        foreach (var log in logs)
        {
            var user = await _context.user.FindAsync(log.UserId);

            result.Add(new ActivityLogVM
            {
                Id = log.Id,
                UserName = user?.UserLoginName ?? "Unknown",
                Role = user?.Role ?? "-",
                ActionType = log.ActionType,
                EntityName = log.EntityName,
                Timestamp = log.Timestamp
            });
        }

        return result;
    }

    public async Task<List<ActivityLogVM>> GetByUserAsync(int userId)
    {
        var logs = await _context.userActivityLog
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.Timestamp)
            .ToListAsync();

        var user = await _context.user.FindAsync(userId);

        return logs.Select(log => new ActivityLogVM
        {
            Id = log.Id,
            UserName = user?.UserLoginName ?? "Unknown",
            Role = user?.Role ?? "-",
            ActionType = log.ActionType,
            EntityName = log.EntityName,
            Timestamp = log.Timestamp
        }).ToList();
    }
}