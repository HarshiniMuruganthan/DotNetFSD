
using FacilityCare.Configuration;

namespace FacilityCare.Modules;

public class SecurityModule
{
    private readonly FacilityConfiguration configuration;

    public SecurityModule()
    {
        configuration = FacilityConfiguration.Instance;
    }

    public void DisplayStatus()
    {
        Console.WriteLine("\n===== SECURITY MODULE =====");

        Console.WriteLine(
            $"Facility Name       : {configuration.FacilityName}"
        );

        Console.WriteLine(
            $"Security Extension  : {configuration.SecurityDeskExtension}"
        );

        Console.WriteLine(
            $"Maintenance Mode    : {(configuration.MaintenanceMode ? "Enabled" : "Disabled")}"
        );

        Console.WriteLine("===========================");
    }

    public FacilityConfiguration GetConfiguration()
    {
        return configuration;
    }
}
