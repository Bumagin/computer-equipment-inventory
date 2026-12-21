using ComputerEquipmentInventory.Models;
using ComputerEquipmentInventory.Services;

var registry = new EquipmentRegistry();
SeedDemoData(registry);

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Учет компьютерной техники в организации");
Console.WriteLine("Консольное приложение (.NET 8)");
Console.WriteLine();

while (true)
{
    PrintMenu();
    Console.Write("Выбор: ");
    var choice = Console.ReadLine()?.Trim();

    try
    {
        switch (choice)
        {
            case "1":
                ListEquipment(registry);
                break;
            case "2":
                AddEquipment(registry);
                break;
            case "3":
                AssignEquipment(registry);
                break;
            case "4":
                ChangeStatus(registry);
                break;
            case "0":
                Console.WriteLine("Выход.");
                return;
            default:
                Console.WriteLine("Неизвестная команда.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }

    Console.WriteLine();
}

static void PrintMenu()
{
    Console.WriteLine("1 - Список техники");
    Console.WriteLine("2 - Добавить единицу");
    Console.WriteLine("3 - Закрепить за сотрудником");
    Console.WriteLine("4 - Изменить статус");
    Console.WriteLine("0 - Выход");
}

static void ListEquipment(EquipmentRegistry registry)
{
    var items = registry.GetAll();
    if (items.Count == 0)
    {
        Console.WriteLine("Реестр пуст.");
        return;
    }

    Console.WriteLine("Инв. номер | Наименование | Тип | Статус | Ответственный | Подразделение");
    foreach (var item in items)
    {
        Console.WriteLine(item);
    }
}

static void AddEquipment(EquipmentRegistry registry)
{
    Console.Write("Инвентарный номер: ");
    var inventoryNumber = ReadRequired();
    Console.Write("Наименование: ");
    var name = ReadRequired();
    Console.Write("Тип (ноутбук, монитор, ПК...): ");
    var type = ReadRequired();
    Console.Write("Серийный номер: ");
    var serial = ReadRequired();
    Console.Write("Дата покупки (гггг-мм-дд): ");
    var purchaseDate = DateOnly.Parse(ReadRequired());

    registry.Add(new Equipment
    {
        InventoryNumber = inventoryNumber,
        Name = name,
        Type = type,
        SerialNumber = serial,
        PurchaseDate = purchaseDate
    });

    Console.WriteLine("Единица добавлена.");
}

static void AssignEquipment(EquipmentRegistry registry)
{
    Console.Write("Инвентарный номер: ");
    var inventoryNumber = ReadRequired();
    Console.Write("ФИО сотрудника: ");
    var assignee = ReadRequired();
    Console.Write("Подразделение: ");
    var department = ReadRequired();
    registry.Assign(inventoryNumber, assignee, department);
    Console.WriteLine("Техника закреплена, статус: в эксплуатации.");
}

static void ChangeStatus(EquipmentRegistry registry)
{
    Console.Write("Инвентарный номер: ");
    var inventoryNumber = ReadRequired();
    Console.WriteLine("Статусы: 0 - на складе, 1 - в эксплуатации, 2 - в ремонте, 3 - списано");
    Console.Write("Код статуса: ");
    var status = (EquipmentStatus)int.Parse(ReadRequired());
    registry.ChangeStatus(inventoryNumber, status);
    Console.WriteLine($"Статус обновлен: {status.ToDisplayName()}");
}

static string ReadRequired()
{
    var value = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(value))
    {
        throw new InvalidOperationException("Значение не может быть пустым.");
    }

    return value;
}

static void SeedDemoData(EquipmentRegistry registry)
{
    registry.Add(new Equipment
    {
        InventoryNumber = "INV-0001",
        Name = "Ноутбук Lenovo ThinkPad T14",
        Type = "ноутбук",
        SerialNumber = "PF-123456",
        PurchaseDate = new DateOnly(2024, 3, 15),
        Status = EquipmentStatus.InUse,
        Assignee = "Иванов И.И.",
        Department = "ИТ"
    });
    registry.Add(new Equipment
    {
        InventoryNumber = "INV-0002",
        Name = "Монитор Dell P2422H",
        Type = "монитор",
        SerialNumber = "CN-987654",
        PurchaseDate = new DateOnly(2023, 11, 2),
        Status = EquipmentStatus.InStock
    });
}
