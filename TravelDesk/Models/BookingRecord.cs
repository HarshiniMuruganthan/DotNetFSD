
namespace TravelDesk.Models;

public class BookingRecord
{
    public string ProviderName { get; set; } = string.Empty;

    public BookingRequest Request { get; set; } = new();

    public BookingResponse Response { get; set; } = new();
}
