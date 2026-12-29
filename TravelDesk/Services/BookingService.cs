using TravelDesk.Interfaces;
using TravelDesk.Models;

namespace TravelDesk.Services;

public class BookingService
{
    private readonly BookingValidator validator;
    private readonly BookingHistory history;

    public BookingService(
        BookingValidator validator,
        BookingHistory history)
    {
        this.validator = validator;
        this.history = history;
    }

    public BookingResponse ProcessBooking(
        IHotelBookingService provider,
        BookingRequest request)
    {
        // Step 1: Validate request.
        if (!validator.Validate(request, out string errorMessage))
        {
            return new BookingResponse
            {
                IsSuccess = false,
                TotalAmountINR = 0m,
                Message = errorMessage
            };
        }

        // Step 2: Call selected provider using common interface.
        try
        {
            BookingResponse response = provider.BookHotel(request);

            // Step 3: Store only successful bookings.
            if (response.IsSuccess)
            {
                history.Add(new BookingRecord
                {
                    ProviderName = provider.ProviderName,
                    Request = request,
                    Response = response
                });
            }

            // Step 4: Return normalized response.
            return response;
        }
        catch (Exception ex)
        {
            return new BookingResponse
            {
                IsSuccess = false,
                TotalAmountINR = 0m,
                Message = $"Booking failed: {ex.Message}"
            };
        }
    }
}