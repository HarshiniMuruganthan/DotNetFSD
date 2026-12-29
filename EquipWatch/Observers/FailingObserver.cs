
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class FailingObserver : IEquipmentObserver
{
    public string ObserverName => "Failing Test Observer";

    public void Update(EquipmentStatusChangedEventArgs eventArgs)
    {
        throw new InvalidOperationException(
            "Simulated observer notification failure."
        );
    }
}
