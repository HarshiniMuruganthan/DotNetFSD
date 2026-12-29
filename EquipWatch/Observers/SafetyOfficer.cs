
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class SafetyOfficer : IEquipmentObserver
{
    public string ObserverName => "Safety Officer";

    public void Update(EquipmentStatusChangedEventArgs eventArgs)
    {
        Console.WriteLine("\n[SAFETY OFFICER]");

        Console.WriteLine(
            $"Received update for {eventArgs.EquipmentName}."
        );

        Console.WriteLine($"New Status: {eventArgs.NewStatus}");

        if (eventArgs.NewStatus == EquipmentStatus.Warning ||
            eventArgs.NewStatus == EquipmentStatus.Stopped)
        {
            Console.WriteLine("Safety attention required!");
        }
    }
}
