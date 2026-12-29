
using FacilityCare.Configuration;

namespace FacilityCare.Modules;

public class MaintenanceModule
{
    private readonly FacilityConfiguration configuration;

    public MaintenanceModule()
    {
        configuration = FacilityConfiguration.Instance;
    }

    public void DisplayStatus()
    {
        Console.WriteLine("\n===== MAINTENANCE MODULE =====");

        Console.WriteLine(
            $"Facility Name    : {configuration.FacilityName}"
        );

        Console.WriteLine(
            $"Maintenance Mode : {(configuration.MaintenanceMode ? "Enabled" : "Disabled")}"
        );

        Console.WriteLine("==============================");
    }

    public void ChangeMaintenanceMode(bool status)
    {
        configuration.UpdateMaintenanceMode(status);
    }

    public FacilityConfiguration GetConfiguration()
    {
        return configuration;
    }
}
