
using EquipWatch.Models;

namespace EquipWatch.Interfaces;

public interface IEquipmentObserver
{
    string ObserverName { get; }

    void Update(EquipmentStatusChangedEventArgs eventArgs);
}
