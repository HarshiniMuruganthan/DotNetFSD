using TravelDesk.Models;

namespace TravelDesk.Services;

public class BookingValidator
{
    public bool Validate(
        BookingRequest request,
        out string errorMessage)
    {
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(request.EmployeeId))
        {
            errorMessage = "Employee ID cannot be empty.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(request.HotelCode))
        {
            errorMessage = "Hotel code cannot be empty.";
            return false;
        }

        if (request.NumberOfNights < 1 ||
            request.NumberOfNights > 30)
        {
            errorMessage = "Number of nights must be between 1 and 30.";
            return false;
        }

        if (request.RoomType != "Standard" &&
            request.RoomType != "Deluxe")
        {
            errorMessage = "Room type must be Standard or Deluxe.";
            return false;
        }

        if (request.TotalAmount <= 0)
        {
            errorMessage = "Booking amount must be greater than zero.";
            return false;
        }

        if (request.TotalAmount > 100000)
        {
            errorMessage = "Booking amount cannot exceed INR 100000.";
            return false;
        }

        if (decimal.Round(request.TotalAmount, 2) != request.TotalAmount)
        {
            errorMessage = "Booking amount cannot have more than two decimal places.";
            return false;
        }

        try
        {
            request.CheckInDate.AddDays(request.NumberOfNights);
        }
        catch (ArgumentOutOfRangeException)
        {
            errorMessage = "Invalid check-in date or checkout date.";
            return false;
        }

        return true;
    }
}