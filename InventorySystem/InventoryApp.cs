using System;
using System.Collections.Generic;

public class InventoryApp
{
  private readonly InventoryLogger<InventoryItem> _logger;

  public InventoryApp(string filePath)
  {
    _logger = new InventoryLogger<InventoryItem>(filePath);
  }

  public void SeedSampleData()
  {
    _logger.Add(new InventoryItem(1, "Laptop", 10, DateTime.Now.AddDays(-5)));
    _logger.Add(new InventoryItem(2, "Monitor", 20, DateTime.Now.AddDays(-2)));
    _logger.Add(new InventoryItem(3, "Keyboard", 50, DateTime.Now.AddDays(-1)));
    _logger.Add(new InventoryItem(4, "Mouse", 100, DateTime.Now));
    _logger.Add(new InventoryItem(5, "Printer", 5, DateTime.Now));
  }

  public void SaveData() => _logger.SaveToFile();

  public void LoadData() => _logger.LoadFromFile();

  public void PrintAllItems()
  {
    var items = _logger.GetAll();
    if (items.Count == 0)
    {
      Console.WriteLine("No inventory items to display.");
      return;
    }
    Console.WriteLine("Inventory Items:");
    foreach (var item in items)
    {
      Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Qty: {item.Quantity}, DateAdded: {item.DateAdded:yyyy-MM-dd}");
    }
  }

  public void ClearMemory()
  {
    _logger.Clear();
  }
}