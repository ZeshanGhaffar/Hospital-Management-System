using Hospital.Shared.ViewModels;
using JwtAuth.Services.Interfaces;
//using JwtAuth.ViewModels;

namespace JwtAuth.Services.Implementations
{
    public class SlotService : ISlotService
    {
        public List<SlotVM> GenerateSlots(DateTime start, DateTime end, int duration)
        {
            var slots = new List<SlotVM>();

            if (start >= end || duration <= 0)
                return slots;

            while (start < end)
            {
                var next = start.AddMinutes(duration);

                if (next > end)
                    break;

                slots.Add(new SlotVM
                {
                    Start = start,
                    End = next
                });

                start = next;
            }

            return slots;
        }
    }
}
