
using System.Globalization;
using TravelDesk.Interfaces;
using TravelDesk.Models;
using TravelDesk.Providers;

namespace TravelDesk.Adapters;

public class LegacyHotelAdapter : IHotelBookingService
{
    private readonly LegacyHotelProvider legacyProvider;

    public string ProviderName => "Legacy Hotel Provider";

    public LegacyHotelAdapter(LegacyHotelProvider legacyProvider)
    {
        this.legacyProvider = legacyProvider;
    }

    public BookingResponse BookHotel(BookingRequest request)
    {
        // Convert check-in date
        string arrivalDate = request.CheckInDate.ToString(
            "yyyyMMdd",
            CultureInfo.InvariantCulture
        );

        // Calculate and convert departure date
        DateTime checkOutDate =
            request.CheckInDate.AddDays(request.NumberOfNights);

        string departureDate = checkOutDate.ToString(
            "yyyyMMdd",
            CultureInfo.InvariantCulture
        );

        // Convert room type
        string roomClass = request.RoomType switch
        {
            "Standard" => "STD",
            "Deluxe" => "DLX",
            _ => string.Empty
        };

        // Convert INR to paise exactly
        int charge = checked(
            (int)(request.TotalAmount * 100m)
        );

        // Call the legacy provider using its original contract
        int resultCode = legacyProvider.BookReservation(
            request.EmployeeId,
            request.HotelCode,
            arrivalDate,
            departureDate,
            roomClass,
            charge
        );

        // Convert legacy response into common response
        if (resultCode == 0)
        {
            return new BookingResponse
            {
                IsSuccess = true,
                ReservationReference =
                    legacyProvider.ConfirmationNumber,
                TotalAmountINR =
                    legacyProvider.ChargedAmount / 100m,
                Message =
                    "Legacy hotel reservation completed successfully."
            };
        }

        if (resultCode == 1)
        {
            return new BookingResponse
            {
                IsSuccess = false,
                TotalAmountINR = 0m,
                Message = "Hotel is currently unavailable."
            };
        }

        return new BookingResponse
        {
            IsSuccess = false,
            TotalAmountINR = 0m,
            Message = "Legacy provider rejected the booking request."
        };
    }
}
