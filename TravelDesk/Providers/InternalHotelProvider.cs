
using TravelDesk.Interfaces;
using TravelDesk.Models;

namespace TravelDesk.Providers;

public class InternalHotelProvider : IHotelBookingService
{
    public string ProviderName => "Internal Hotel Provider";

    public BookingResponse BookHotel(BookingRequest request)
    {
        Console.WriteLine("\n[INTERNAL PROVIDER]");
        Console.WriteLine("Processing hotel reservation...");

        return new BookingResponse
        {
            IsSuccess = true,
            ReservationReference = "INT-" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
            TotalAmountINR = request.TotalAmount,
            Message = "Hotel reservation completed successfully."
        };
    }
}
