
namespace TravelDesk.Providers;

public class LegacyHotelProvider
{
    public int BookReservation(
        string customerReference,
        string propertyReference,
        string arrivalDate,
        string departureDate,
        string roomClass,
        int charge)
    {
        Console.WriteLine("\n[LEGACY PROVIDER RECEIVED REQUEST]");
        Console.WriteLine($"Customer Reference : {customerReference}");
        Console.WriteLine($"Property Reference : {propertyReference}");
        Console.WriteLine($"Arrival Date       : {arrivalDate}");
        Console.WriteLine($"Departure Date     : {departureDate}");
        Console.WriteLine($"Room Class         : {roomClass}");
        Console.WriteLine($"Charge (Paise)     : {charge}");

        // Validate hotel code
        if (propertyReference != "H101" &&
            propertyReference != "H102")
        {
            return 2;
        }

        // Validate room class
        if (roomClass != "STD" && roomClass != "DLX")
        {
            return 2;
        }

        // Validate request fields
        if (string.IsNullOrWhiteSpace(customerReference) ||
            !DateTime.TryParseExact(
                arrivalDate,
                "yyyyMMdd",
                null,
                System.Globalization.DateTimeStyles.None,
                out _) ||
            !DateTime.TryParseExact(
                departureDate,
                "yyyyMMdd",
                null,
                System.Globalization.DateTimeStyles.None,
                out _) ||
            charge <= 0)
        {
            return 2;
        }

        // H102 is unavailable
        if (propertyReference == "H102")
        {
            return 1;
        }

        // Successful reservation
        ConfirmationNumber =
            "LEG-" + Guid.NewGuid().ToString("N")[..8].ToUpper();

        ChargedAmount = charge;

        return 0;
    }

    public string ConfirmationNumber { get; private set; } = string.Empty;

    public int ChargedAmount { get; private set; }
}
