
namespace EquipWatch.Models;

public class EquipmentStatusChangedEventArgs : EventArgs
{
    public string EquipmentId { get; }
    public string EquipmentName { get; }
    public EquipmentStatus PreviousStatus { get; }
    public EquipmentStatus NewStatus { get; }
    public DateTime EventTimestamp { get; }

    public EquipmentStatusChangedEventArgs(
        string equipmentId,
        string equipmentName,
        EquipmentStatus previousStatus,
        EquipmentStatus newStatus)
    {
        EquipmentId = equipmentId;
        EquipmentName = equipmentName;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        EventTimestamp = DateTime.Now;
    }
}
