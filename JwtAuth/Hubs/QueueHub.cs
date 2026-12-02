using Microsoft.AspNetCore.SignalR;

namespace API.Hubs;

public class QueueHub : Hub
{
    public async Task JoinDoctorQueueGroup(int doctorId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"DoctorQueue_{doctorId}");
    }

    public async Task LeaveDoctorQueueGroup(int doctorId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"DoctorQueue_{doctorId}");
    }
}