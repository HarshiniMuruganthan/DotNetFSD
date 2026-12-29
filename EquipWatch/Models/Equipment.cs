
namespace EquipWatch.Models;

public class Equipment
{
    public string EquipmentId { get; }
    public string EquipmentName { get; }
    public EquipmentStatus Status { get; private set; }

    public Equipment(string equipmentId, string equipmentName, EquipmentStatus status)
    {
        EquipmentId = equipmentId;
        EquipmentName = equipmentName;
        Status = status;
    }

    public void UpdateStatus(EquipmentStatus newStatus)
    {
        Status = newStatus;
    }
}

public enum EquipmentStatus
{
    Running,
    Warning,
    Stopped,
    UnderMaintenance
}
