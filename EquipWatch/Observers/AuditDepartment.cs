
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class AuditDepartment : IEquipmentObserver
{
    private readonly List<EquipmentStatusChangedEventArgs> auditHistory = new();

    public string ObserverName => "Audit Department";

    public void Update(EquipmentStatusChangedEventArgs eventArgs)
    {
        auditHistory.Add(eventArgs);

        Console.WriteLine(
            $"[AUDIT] Status change recorded for {eventArgs.EquipmentId}."
        );
    }

    public void DisplayHistory()
    {
        Console.WriteLine("\n========== AUDIT HISTORY ==========");

        if (auditHistory.Count == 0)
        {
            Console.WriteLine("No audit records available.");
            return;
        }

        foreach (EquipmentStatusChangedEventArgs record in auditHistory)
        {
            Console.WriteLine($"Equipment ID : {record.EquipmentId}");
            Console.WriteLine($"Equipment    : {record.EquipmentName}");
            Console.WriteLine($"Previous     : {record.PreviousStatus}");
            Console.WriteLine($"New Status   : {record.NewStatus}");
            Console.WriteLine($"Timestamp    : {record.EventTimestamp}");
            Console.WriteLine("-----------------------------------");
        }
    }
}
