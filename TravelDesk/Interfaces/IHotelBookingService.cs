
using TravelDesk.Models;

namespace TravelDesk.Interfaces;

public interface IHotelBookingService
{
    string ProviderName { get; }

    BookingResponse BookHotel(BookingRequest request);
}
