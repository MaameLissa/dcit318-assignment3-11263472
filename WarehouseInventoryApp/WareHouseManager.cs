using System;

public class WareHouseManager
{
  private InventoryRepository<ElectronicItem> _electronics = new();
  private InventoryRepository<GroceryItem> _groceries = new();

  public void SeedData()
  {
    _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "Dell", 24));
    _electronics.AddItem(new ElectronicItem(2, "Smartphone", 25, "Samsung", 12));
    _electronics.AddItem(new ElectronicItem(3, "Headphones", 50, "Sony", 6));

    _groceries.AddItem(new GroceryItem(1, "Apple", 100, DateTime.Now.AddDays(7)));
    _groceries.AddItem(new GroceryItem(2, "Milk", 30, DateTime.Now.AddDays(5)));
    _groceries.AddItem(new GroceryItem(3, "Bread", 20, DateTime.Now.AddDays(2)));
  }

  public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
  {
    foreach (var item in repo.GetAllItems())
    {
      Console.WriteLine(ItemToString(item));
    }
  }

  private string ItemToString(IInventoryItem item)
  {
    if (item is ElectronicItem e)
      return $"[Electronic] ID: {e.Id}, Name: {e.Name}, Brand: {e.Brand}, Quantity: {e.Quantity}, Warranty: {e.WarrantyMonths} months";
    if (item is GroceryItem g)
      return $"[Grocery] ID: {g.Id}, Name: {g.Name}, Expiry: {g.ExpiryDate:yyyy-MM-dd}, Quantity: {g.Quantity}";
    return $"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}";
  }

  public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
  {
    try
    {
      var item = repo.GetItemById(id);
      int newQty = item.Quantity + quantity;
      repo.UpdateQuantity(id, newQty);
      Console.WriteLine($"Stock increased for item ID {id}. New quantity: {newQty}");
    }
    catch (ItemNotFoundException ex)
    {
      Console.WriteLine($"Error: {ex.Message}");
    }
    catch (InvalidQuantityException ex)
    {
      Console.WriteLine($"Error: {ex.Message}");
    }
  }

  public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
  {
    try
    {
      repo.RemoveItem(id);
      Console.WriteLine($"Item with ID {id} removed.");
    }
    catch (ItemNotFoundException ex)
    {
      Console.WriteLine($"Error: {ex.Message}");
    }
  }

  public InventoryRepository<ElectronicItem> GetElectronicsRepo() => _electronics;
  public InventoryRepository<GroceryItem> GetGroceriesRepo() => _groceries;
}