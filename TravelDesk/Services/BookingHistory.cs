using TravelDesk.Models;

namespace TravelDesk.Services;

public class BookingHistory
{
    private readonly List<BookingRecord> records = new();

    public void Add(BookingRecord record)
    {
        if (record.Response.IsSuccess)
        {
            records.Add(record);
        }
    }

    public void DisplayHistory()
    {
        Console.WriteLine("\n========== BOOKING HISTORY ==========");

        if (records.Count == 0)
        {
            Console.WriteLine("No successful bookings found.");
            return;
        }

        for (int i = 0; i < records.Count; i++)
        {
            BookingRecord record = records[i];

            Console.WriteLine($"\nBooking {i + 1}");
            Console.WriteLine("------------------------------------");
            Console.WriteLine($"Provider       : {record.ProviderName}");
            Console.WriteLine($"Employee ID    : {record.Request.EmployeeId}");
            Console.WriteLine($"Hotel Code     : {record.Request.HotelCode}");
            Console.WriteLine(
                $"Check-in Date  : {record.Request.CheckInDate:yyyy-MM-dd}");

            Console.WriteLine(
                $"Nights         : {record.Request.NumberOfNights}");

            Console.WriteLine($"Room Type      : {record.Request.RoomType}");

            Console.WriteLine(
                $"Amount         : INR {record.Request.TotalAmount:F2}");

            Console.WriteLine(
                $"Reservation    : {record.Response.ReservationReference}");

            Console.WriteLine($"Status         : Successful");
            Console.WriteLine($"Message        : {record.Response.Message}");
        }

        Console.WriteLine("\n=====================================");
        Console.WriteLine($"Total Successful Bookings: {records.Count}");
    }
}