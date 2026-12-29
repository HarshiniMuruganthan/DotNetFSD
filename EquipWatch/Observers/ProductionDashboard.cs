
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class ProductionDashboard : IEquipmentObserver
{
    public string ObserverName => "Production Dashboard";

    public void Update(EquipmentStatusChangedEventArgs eventArgs)
    {
        Console.WriteLine("\n[PRODUCTION DASHBOARD UPDATE]");

        Console.WriteLine($"Equipment ID : {eventArgs.EquipmentId}");
        Console.WriteLine($"Equipment    : {eventArgs.EquipmentName}");
        Console.WriteLine($"Previous     : {eventArgs.PreviousStatus}");
        Console.WriteLine($"New Status   : {eventArgs.NewStatus}");
        Console.WriteLine($"Timestamp    : {eventArgs.EventTimestamp}");
    }
}
