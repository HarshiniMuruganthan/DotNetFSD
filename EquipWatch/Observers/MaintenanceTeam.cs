
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class MaintenanceTeam : IEquipmentObserver
{
    public string ObserverName => "Maintenance Team";

    public void Update(EquipmentStatusChangedEventArgs eventArgs)
    {
        if (eventArgs.NewStatus == EquipmentStatus.Warning ||
            eventArgs.NewStatus == EquipmentStatus.Stopped)
        {
            Console.WriteLine("\n[MAINTENANCE ALERT]");

            Console.WriteLine($"Equipment ID : {eventArgs.EquipmentId}");
            Console.WriteLine($"Equipment    : {eventArgs.EquipmentName}");
            Console.WriteLine($"Previous     : {eventArgs.PreviousStatus}");
            Console.WriteLine($"New Status   : {eventArgs.NewStatus}");
            Console.WriteLine($"Timestamp    : {eventArgs.EventTimestamp}");
        }
    }
}
