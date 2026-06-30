using Hospital.Shared.ViewModels;
//using JwtAuth.ViewModels;

namespace JwtAuth.Services.Interfaces
{
    public interface ISlotService
    {
        List<SlotVM> GenerateSlots(DateTime start, DateTime end, int duration);
    }
}
