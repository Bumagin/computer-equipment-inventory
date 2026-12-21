using ComputerEquipmentInventory.Models;

namespace ComputerEquipmentInventory.Services;

/// <summary>
/// Реестр техники в памяти процесса.
/// </summary>
public sealed class EquipmentRegistry
{
    private readonly Dictionary<string, Equipment> _items = new(StringComparer.OrdinalIgnoreCase);

    public void Add(Equipment equipment)
    {
        if (!_items.TryAdd(equipment.InventoryNumber, equipment))
        {
            throw new InvalidOperationException(
                $"Оборудование с инвентарным номером «{equipment.InventoryNumber}» уже есть в реестре.");
        }
    }

    public IReadOnlyCollection<Equipment> GetAll() =>
        _items.Values.OrderBy(x => x.InventoryNumber).ToArray();

    public Equipment GetRequired(string inventoryNumber)
    {
        if (!_items.TryGetValue(inventoryNumber, out var equipment))
        {
            throw new KeyNotFoundException($"Не найдено: {inventoryNumber}");
        }

        return equipment;
    }

    public void Assign(string inventoryNumber, string assignee, string department)
    {
        var equipment = GetRequired(inventoryNumber);
        equipment.Assignee = assignee;
        equipment.Department = department;
        equipment.Status = EquipmentStatus.InUse;
    }

    public void ChangeStatus(string inventoryNumber, EquipmentStatus status)
    {
        var equipment = GetRequired(inventoryNumber);
        equipment.Status = status;
        if (status is EquipmentStatus.InStock or EquipmentStatus.WrittenOff)
        {
            equipment.Assignee = null;
        }
    }

    public int Count => _items.Count;
}
