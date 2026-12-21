namespace ComputerEquipmentInventory.Models;

/// <summary>
/// Единица компьютерной техники организации.
/// </summary>
public sealed class Equipment
{
    public required string InventoryNumber { get; init; }
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required string SerialNumber { get; set; }
    public DateOnly PurchaseDate { get; set; }
    public EquipmentStatus Status { get; set; } = EquipmentStatus.InStock;
    public string? Assignee { get; set; }
    public string? Department { get; set; }

    public override string ToString()
    {
        var assignee = string.IsNullOrWhiteSpace(Assignee) ? "-" : Assignee;
        var department = string.IsNullOrWhiteSpace(Department) ? "-" : Department;
        return $"{InventoryNumber} | {Name} | {Type} | {Status.ToDisplayName()} | {assignee} | {department}";
    }
}
