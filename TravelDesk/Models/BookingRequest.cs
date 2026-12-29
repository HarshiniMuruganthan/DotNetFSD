
namespace TravelDesk.Models;

public class BookingRequest
{
    public string EmployeeId { get; set; } = string.Empty;

    public string HotelCode { get; set; } = string.Empty;

    public DateTime CheckInDate { get; set; }

    public int NumberOfNights { get; set; }

    public string RoomType { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }
}
