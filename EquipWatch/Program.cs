
using EquipWatch.Models;
using EquipWatch.Observers;
using EquipWatch.Publishers;
using EquipWatch.Interfaces;
using EquipWatch.Utilities;

namespace EquipWatch;

class Program
{
    static void Main(string[] args)
    {
        EquipmentMonitor monitor = new EquipmentMonitor();

        // Create observer objects
        MaintenanceTeam maintenance = new MaintenanceTeam();
        ProductionDashboard dashboard = new ProductionDashboard();
        AuditDepartment audit = new AuditDepartment();
        SafetyOfficer safety = new SafetyOfficer();
        FailingObserver failing = new FailingObserver();

        // Initial subscriptions
        monitor.Subscribe("EQ101", maintenance);
        monitor.Subscribe("EQ101", dashboard);
        monitor.Subscribe("EQ101", audit);

        monitor.Subscribe("EQ102", dashboard);

        int choice;

        do
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          EQUIPWATCH SYSTEM");
            Console.WriteLine("======================================");
            Console.WriteLine("1. Display Equipment Statuses");
            Console.WriteLine("2. Subscribe an Observer");
            Console.WriteLine("3. Unsubscribe an Observer");
            Console.WriteLine("4. Change Equipment Status");
            Console.WriteLine("5. Display Subscriptions");
            Console.WriteLine("6. Display Audit History");
            Console.WriteLine("7. Demonstrate Observer Failure Handling");
            Console.WriteLine("8. Exit");
            Console.WriteLine("======================================");

            choice = InputHelper.ReadInteger("Enter your choice: ");

            switch (choice)
            {
                case 1:
                    monitor.DisplayEquipment();
                    break;

                case 2:
                    SubscribeObserver(monitor, maintenance,
                        dashboard, audit, safety, failing);
                    break;

                case 3:
                    UnsubscribeObserver(monitor, maintenance,
                        dashboard, audit, safety, failing);
                    break;

                case 4:
                    ChangeStatus(monitor);
                    break;

                case 5:
                    monitor.DisplaySubscriptions();
                    break;

                case 6:
                    audit.DisplayHistory();
                    break;

                case 7:
                    DemonstrateFailure(monitor, failing, safety);
                    break;

                case 8:
                    Console.WriteLine("Exiting EquipWatch. Goodbye!");
                    break;

                default:
                    Console.WriteLine(
                        "Invalid menu option. Please select between 1 and 8."
                    );
                    break;
            }

        } while (choice != 8);
    }

    static IEquipmentObserver? SelectObserver(
        MaintenanceTeam maintenance,
        ProductionDashboard dashboard,
        AuditDepartment audit,
        SafetyOfficer safety,
        FailingObserver failing)
    {
        Console.WriteLine("\nSelect Observer:");
        Console.WriteLine("1. Maintenance Team");
        Console.WriteLine("2. Production Dashboard");
        Console.WriteLine("3. Audit Department");
        Console.WriteLine("4. Safety Officer");
        Console.WriteLine("5. Failing Test Observer");

        int observerChoice = InputHelper.ReadInteger("Enter observer choice: ");

        return observerChoice switch
        {
            1 => maintenance,
            2 => dashboard,
            3 => audit,
            4 => safety,
            5 => failing,
            _ => null
        };
    }

    static void SubscribeObserver(
        EquipmentMonitor monitor,
        MaintenanceTeam maintenance,
        ProductionDashboard dashboard,
        AuditDepartment audit,
        SafetyOfficer safety,
        FailingObserver failing)
    {
        string equipmentId =
            InputHelper.ReadText("Enter equipment ID: ").ToUpper();

        IEquipmentObserver? observer = SelectObserver(
            maintenance, dashboard, audit, safety, failing
        );

        if (observer == null)
        {
            Console.WriteLine("Invalid observer selection.");
            return;
        }

        monitor.Subscribe(equipmentId, observer);
    }

    static void UnsubscribeObserver(
        EquipmentMonitor monitor,
        MaintenanceTeam maintenance,
        ProductionDashboard dashboard,
        AuditDepartment audit,
        SafetyOfficer safety,
        FailingObserver failing)
    {
        string equipmentId =
            InputHelper.ReadText("Enter equipment ID: ").ToUpper();

        IEquipmentObserver? observer = SelectObserver(
            maintenance, dashboard, audit, safety, failing
        );

        if (observer == null)
        {
            Console.WriteLine("Invalid observer selection.");
            return;
        }

        monitor.Unsubscribe(equipmentId, observer);
    }

    static void ChangeStatus(EquipmentMonitor monitor)
    {
        string equipmentId =
            InputHelper.ReadText("Enter equipment ID: ").ToUpper();

        EquipmentStatus newStatus = InputHelper.ReadStatus();

        monitor.ChangeEquipmentStatus(equipmentId, newStatus);
    }

    static void DemonstrateFailure(
        EquipmentMonitor monitor,
        FailingObserver failing,
        SafetyOfficer safety)
    {
        Console.WriteLine("\n===== FAILURE HANDLING DEMONSTRATION =====");

        string equipmentId = "EQ101";

        // Subscribe the failing and working observers.
        monitor.Subscribe(equipmentId, failing);
        monitor.Subscribe(equipmentId, safety);

        // Change status to Running as specified in O08.
        // In the acceptance-test sequence, EQ101 is Stopped at this point.
        monitor.ChangeEquipmentStatus(
            equipmentId,
            EquipmentStatus.Running
        );

        Console.WriteLine("\nFailure handling demonstration completed.");

        Console.WriteLine(
            "Check that the equipment status was updated and the " +
            "working observer received the notification."
        );
    }
}
