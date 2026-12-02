using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class RoomService : IRoomService
{
    private readonly HospitalManagementSContext _context;
    public RoomService(HospitalManagementSContext context) => _context = context;

    public async Task<IEnumerable<Room>> GetAllRoomsAsync() =>
        await _context.Rooms.Include(r => r.Department).Where(r => r.IsActive).ToListAsync();

    public async Task<Room?> GetRoomByIdAsync(int id) =>
        await _context.Rooms.Include(r => r.Department).FirstOrDefaultAsync(r => r.Id == id);

    public async Task<bool> CreateRoomAsync(Room room)
    {
        _context.Rooms.Add(room);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateRoomAsync(Room room)
    {
        var existingRoom = await _context.Rooms.FindAsync(room.Id);
        if (existingRoom == null) return false;

        existingRoom.RoomNumber = room.RoomNumber;
        existingRoom.RoomType = room.RoomType;
        existingRoom.DepartmentId = room.DepartmentId;
        existingRoom.IsAvailable = room.IsAvailable;

        _context.Rooms.Update(existingRoom);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteRoomAsync(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return false;

        room.IsActive = false; // Enterprise Soft Delete Standard
        _context.Rooms.Update(room);
        return await _context.SaveChangesAsync() > 0;
    }
}