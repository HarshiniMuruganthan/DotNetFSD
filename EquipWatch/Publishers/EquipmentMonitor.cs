
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Publishers;

public class EquipmentMonitor
{
    private readonly Dictionary<string, Equipment> equipmentList = new();

    private readonly Dictionary<string, List<IEquipmentObserver>> subscriptions = new();

    public EquipmentMonitor()
    {
        AddEquipment(new Equipment("EQ101", "Hydraulic Press", EquipmentStatus.Running));
        AddEquipment(new Equipment("EQ102", "Packaging Conveyor", EquipmentStatus.Running));
    }

    private void AddEquipment(Equipment equipment)
    {
        equipmentList.Add(equipment.EquipmentId, equipment);
        subscriptions.Add(equipment.EquipmentId, new List<IEquipmentObserver>());
    }

    public void Subscribe(string equipmentId, IEquipmentObserver observer)
    {
        if (!equipmentList.ContainsKey(equipmentId))
        {
            Console.WriteLine("Equipment not found.");
            return;
        }

        List<IEquipmentObserver> observers = subscriptions[equipmentId];

        bool alreadySubscribed = observers.Any(
            item => ReferenceEquals(item, observer)
        );

        if (alreadySubscribed)
        {
            Console.WriteLine($"{observer.ObserverName} is already subscribed to {equipmentId}.");
            return;
        }

        observers.Add(observer);

        Console.WriteLine(
            $"{observer.ObserverName} subscribed successfully to {equipmentId}."
        );
    }

    public void Unsubscribe(string equipmentId, IEquipmentObserver observer)
    {
        if (!equipmentList.ContainsKey(equipmentId))
        {
            Console.WriteLine("Equipment not found.");
            return;
        }

        List<IEquipmentObserver> observers = subscriptions[equipmentId];

        IEquipmentObserver? existingObserver = observers.FirstOrDefault(
            item => ReferenceEquals(item, observer)
        );

        if (existingObserver == null)
        {
            Console.WriteLine(
                $"{observer.ObserverName} is not subscribed to {equipmentId}."
            );
            return;
        }

        observers.Remove(existingObserver);

        Console.WriteLine(
            $"{observer.ObserverName} unsubscribed successfully from {equipmentId}."
        );
    }

    public void ChangeEquipmentStatus(
        string equipmentId,
        EquipmentStatus newStatus)
    {
        if (!equipmentList.TryGetValue(equipmentId, out Equipment? equipment))
        {
            Console.WriteLine("Invalid equipment ID. Equipment not found.");
            return;
        }

        EquipmentStatus previousStatus = equipment.Status;

        if (previousStatus == newStatus)
        {
            Console.WriteLine("Equipment status is unchanged. No notification sent.");
            return;
        }

        equipment.UpdateStatus(newStatus);

        Console.WriteLine(
            $"\n{equipment.EquipmentName} status changed: {previousStatus} -> {newStatus}"
        );

        EquipmentStatusChangedEventArgs eventArgs =
            new EquipmentStatusChangedEventArgs(
                equipment.EquipmentId,
                equipment.EquipmentName,
                previousStatus,
                newStatus
            );

        NotifyObservers(equipmentId, eventArgs);
    }

    private void NotifyObservers(
        string equipmentId,
        EquipmentStatusChangedEventArgs eventArgs)
    {
        // Copy the list so subscription changes during notification
        // do not affect the current notification cycle.
        List<IEquipmentObserver> observers =
            subscriptions[equipmentId].ToList();

        foreach (IEquipmentObserver observer in observers)
        {
            try
            {
                observer.Update(eventArgs);
            }
            catch (Exception exception)
            {
                Console.WriteLine(
                    $"[NOTIFICATION FAILURE] {observer.ObserverName}: {exception.Message}"
                );
            }
        }
    }

    public void DisplayEquipment()
    {
        Console.WriteLine("\n========== EQUIPMENT STATUS ==========");

        foreach (Equipment equipment in equipmentList.Values)
        {
            Console.WriteLine(
                $"ID: {equipment.EquipmentId} | " +
                $"Name: {equipment.EquipmentName} | " +
                $"Status: {equipment.Status}"
            );
        }

        Console.WriteLine("======================================");
    }

    public void DisplaySubscriptions()
    {
        Console.WriteLine("\n========== ACTIVE SUBSCRIPTIONS ==========");

        foreach (var item in subscriptions)
        {
            Console.WriteLine($"\nEquipment: {item.Key}");

            if (item.Value.Count == 0)
            {
                Console.WriteLine("No observers subscribed.");
                continue;
            }

            foreach (IEquipmentObserver observer in item.Value)
            {
                Console.WriteLine($"- {observer.ObserverName}");
            }
        }

        Console.WriteLine("==========================================");
    }

    public Equipment? GetEquipment(string equipmentId)
    {
        equipmentList.TryGetValue(equipmentId, out Equipment? equipment);
        return equipment;
    }
}
