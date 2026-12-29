
namespace TravelDesk.Models;

public class BookingResponse
{
    public bool IsSuccess { get; set; }

    public string ReservationReference { get; set; } = string.Empty;

    public decimal TotalAmountINR { get; set; }

    public string Message { get; set; } = string.Empty;
}
