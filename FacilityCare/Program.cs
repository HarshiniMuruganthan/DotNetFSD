
using FacilityCare.Configuration;
using FacilityCare.Modules;
using FacilityCare.Utilities;

namespace FacilityCare;

class Program
{
    static async Task Main(string[] args)
    {
        VisitorManagement visitorModule = new VisitorManagement();
        MaintenanceModule maintenanceModule = new MaintenanceModule();
        SecurityModule securityModule = new SecurityModule();

        int choice;

        do
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("       FACILITYCARE SYSTEM");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Display Facility Configuration");
            Console.WriteLine("2. Change Maximum Visitor Capacity");
            Console.WriteLine("3. Enable/Disable Maintenance Mode");
            Console.WriteLine("4. Display Visitor Management Status");
            Console.WriteLine("5. Display Security Status");
            Console.WriteLine("6. Verify Shared Instance Identity");
            Console.WriteLine("7. Exit");
            Console.WriteLine("==================================");

            choice = InputHelper.ReadInteger("Enter your choice: ");

            switch (choice)
            {
                case 1:
                    FacilityConfiguration.Instance.DisplayConfiguration();
                    break;

                case 2:
                    int capacity = InputHelper.ReadInteger(
                        "Enter new visitor capacity: "
                    );

                    FacilityConfiguration.Instance
                        .UpdateVisitorCapacity(capacity);
                    break;

                case 3:
                    bool status = InputHelper.ReadYesNo(
                        "Enable maintenance mode? (Y/N): "
                    );

                    maintenanceModule.ChangeMaintenanceMode(status);
                    break;

                case 4:
                    visitorModule.DisplayStatus();
                    break;

                case 5:
                    securityModule.DisplayStatus();
                    break;

                case 6:
                    VerifyInstanceIdentity(
                        visitorModule,
                        maintenanceModule,
                        securityModule
                    );

                    await VerifyConcurrentAccess();
                    break;

                case 7:
                    Console.WriteLine("Exiting FacilityCare. Goodbye!");
                    break;

                default:
                    Console.WriteLine(
                        "Invalid menu option! Please select between 1 and 7."
                    );
                    break;
            }

        } while (choice != 7);
    }

    static void VerifyInstanceIdentity(
        VisitorManagement visitor,
        MaintenanceModule maintenance,
        SecurityModule security)
    {
        FacilityConfiguration first = visitor.GetConfiguration();
        FacilityConfiguration second = maintenance.GetConfiguration();
        FacilityConfiguration third = security.GetConfiguration();

        Console.WriteLine("\n===== INSTANCE IDENTITY TEST =====");

        Console.WriteLine(
            $"Visitor and Maintenance : {ReferenceEquals(first, second)}"
        );

        Console.WriteLine(
            $"Maintenance and Security : {ReferenceEquals(second, third)}"
        );

        Console.WriteLine(
            $"Visitor and Security     : {ReferenceEquals(first, third)}"
        );

        Console.WriteLine(
            $"All modules share same instance: " +
            $"{ReferenceEquals(first, second) && ReferenceEquals(second, third)}"
        );
    }

    static async Task VerifyConcurrentAccess()
    {
        Console.WriteLine("\n===== CONCURRENT ACCESS TEST =====");

        // Each task requests the Singleton instance.
        // No instance is initialized before this test in a fresh process
        // if this option is selected first.

        Task<FacilityConfiguration>[] tasks =
            Enumerable.Range(1, 20)
            .Select(_ => Task.Run(() => FacilityConfiguration.Instance))
            .ToArray();

        FacilityConfiguration[] results = await Task.WhenAll(tasks);

        FacilityConfiguration first = results[0];

        bool allSame = results.All(
            item => ReferenceEquals(first, item)
        );

        Console.WriteLine("Total concurrent requests : 20");
        Console.WriteLine($"All references are same  : {allSame}");
        Console.WriteLine(
            allSame
                ? "Singleton initialization verified successfully."
                : "Singleton identity verification failed."
        );
    }
}
