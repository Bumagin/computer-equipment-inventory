namespace ComputerEquipmentInventory.Models;

/// <summary>
/// Статус единицы компьютерной техники.
/// </summary>
public enum EquipmentStatus
{
    InStock = 0,
    InUse = 1,
    InRepair = 2,
    WrittenOff = 3
}

public static class EquipmentStatusExtensions
{
    public static string ToDisplayName(this EquipmentStatus status) => status switch
    {
        EquipmentStatus.InStock => "на складе",
        EquipmentStatus.InUse => "в эксплуатации",
        EquipmentStatus.InRepair => "в ремонте",
        EquipmentStatus.WrittenOff => "списано",
        _ => status.ToString()
    };
}
