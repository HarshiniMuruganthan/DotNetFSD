
namespace FacilityCare.Configuration;

public sealed class FacilityConfiguration
{
    private static readonly Lazy<FacilityConfiguration> instance =
        new Lazy<FacilityConfiguration>(
            () => new FacilityConfiguration()
        );

    public static FacilityConfiguration Instance
    {
        get { return instance.Value; }
    }

    public string FacilityName { get; private set; }
    public int MaximumVisitorCapacity { get; private set; }
    public bool MaintenanceMode { get; private set; }
    public int SecurityDeskExtension { get; private set; }

    // Private constructor
    private FacilityConfiguration()
    {
        FacilityName = "Harmony Business Park";
        MaximumVisitorCapacity = 150;
        MaintenanceMode = false;
        SecurityDeskExtension = 101;
    }

    public void DisplayConfiguration()
    {
        Console.WriteLine("\n===== FACILITY CONFIGURATION =====");
        Console.WriteLine($"Facility Name       : {FacilityName}");
        Console.WriteLine($"Maximum Visitors    : {MaximumVisitorCapacity}");
        Console.WriteLine($"Maintenance Mode    : {(MaintenanceMode ? "Enabled" : "Disabled")}");
        Console.WriteLine($"Security Extension  : {SecurityDeskExtension}");
        Console.WriteLine("==================================");
    }

    public bool UpdateVisitorCapacity(int capacity)
    {
        if (capacity < 1 || capacity > 500)
        {
            Console.WriteLine("Invalid capacity! Enter a value between 1 and 500.");
            return false;
        }

        MaximumVisitorCapacity = capacity;

        Console.WriteLine("Visitor capacity updated successfully.");
        return true;
    }

    public void UpdateMaintenanceMode(bool status)
    {
        MaintenanceMode = status;

        Console.WriteLine(
            $"Maintenance mode {(status ? "enabled" : "disabled")} successfully."
        );
    }
}
