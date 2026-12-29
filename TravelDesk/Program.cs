
using TravelDesk.Adapters;
using TravelDesk.Interfaces;
using TravelDesk.Models;
using TravelDesk.Providers;
using TravelDesk.Services;
using TravelDesk.Utilities;

namespace TravelDesk;

public class Program
{
    public static void Main(string[] args)
    {
        // Create providers.
        InternalHotelProvider internalProvider =
            new InternalHotelProvider();

        LegacyHotelProvider legacyProvider =
            new LegacyHotelProvider();

        // Create adapter.
        LegacyHotelAdapter legacyAdapter =
            new LegacyHotelAdapter(legacyProvider);

        // Create services.
        BookingValidator validator = new BookingValidator();
        BookingHistory history = new BookingHistory();

        BookingService bookingService =
            new BookingService(validator, history);

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== TRAVEL DESK ==========");
            Console.WriteLine("1. Book using Internal Provider");
            Console.WriteLine("2. Book using Legacy Provider");
            Console.WriteLine("3. View Booking History");
            Console.WriteLine("4. Exit");
            Console.WriteLine("=================================");

            int choice = InputHelper.ReadInteger("Enter your choice: ");

            switch (choice)
            {
                case 1:
                    RunBooking(internalProvider, bookingService);
                    break;

                case 2:
                    RunBooking(legacyAdapter, bookingService);
                    break;

                case 3:
                    history.DisplayHistory();
                    break;

                case 4:
                    running = false;
                    Console.WriteLine("Thank you for using TravelDesk!");
                    break;

                default:
                    Console.WriteLine("Invalid menu choice. Try again.");
                    break;
            }
        }
    }

    private static void RunBooking(
        IHotelBookingService provider,
        BookingService bookingService)
    {
        Console.WriteLine($"\nSelected Provider: {provider.ProviderName}");

        BookingRequest request = new BookingRequest();

        request.EmployeeId =
            InputHelper.ReadText("Enter Employee ID: ");

        request.HotelCode =
            InputHelper.ReadText("Enter Hotel Code: ");

        request.CheckInDate =
            InputHelper.ReadDate("Enter Check-in Date (yyyy-MM-dd): ");

        request.NumberOfNights =
            InputHelper.ReadInteger("Enter Number of Nights: ");

        request.RoomType =
            InputHelper.ReadText("Enter Room Type (Standard/Deluxe): ");

        request.TotalAmount =
            InputHelper.ReadDecimal("Enter Total Amount (INR): ");

        // Same workflow for both providers.
        BookingResponse response =
            bookingService.ProcessBooking(provider, request);

        Console.WriteLine("\n========== BOOKING RESULT ==========");

        Console.WriteLine(
            $"Provider    : {provider.ProviderName}");

        Console.WriteLine(
            $"Status      : {(response.IsSuccess ? "SUCCESS" : "FAILED")}");

        if (response.IsSuccess)
        {
            Console.WriteLine(
                $"Reference   : {response.ReservationReference}");

            Console.WriteLine(
                $"Total Amount: INR {response.TotalAmountINR:F2}");
        }

        Console.WriteLine($"Message     : {response.Message}");
        Console.WriteLine("====================================");
    }
}