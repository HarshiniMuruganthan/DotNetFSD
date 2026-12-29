
using FacilityCare.Configuration;

namespace FacilityCare.Modules;

public class VisitorManagement
{
    private readonly FacilityConfiguration configuration;

    public VisitorManagement()
    {
        configuration = FacilityConfiguration.Instance;
    }

    public void DisplayStatus()
    {
        Console.WriteLine("\n===== VISITOR MANAGEMENT =====");

        Console.WriteLine(
            $"Maximum Visitor Capacity : {configuration.MaximumVisitorCapacity}"
        );

        if (configuration.MaintenanceMode)
        {
            Console.WriteLine("Registration Status      : Unavailable");
            Console.WriteLine("Reason                    : Maintenance is enabled.");
        }
        else
        {
            Console.WriteLine("Registration Status      : Available");
        }

        Console.WriteLine("=============================");
    }

    public FacilityConfiguration GetConfiguration()
    {
        return configuration;
    }
}
