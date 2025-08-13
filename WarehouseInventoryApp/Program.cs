using System;

public class Program
{
  public static void Main()
  {
    var manager = new WareHouseManager();
    manager.SeedData();

    Console.WriteLine("Grocery Items:");
    manager.PrintAllItems(manager.GetGroceriesRepo());

    Console.WriteLine("\nElectronic Items:");
    manager.PrintAllItems(manager.GetElectronicsRepo());

    Console.WriteLine("\n--- Testing Exception Handling ---");

    // Try to add a duplicate item
    try
    {
      manager.GetGroceriesRepo().AddItem(new GroceryItem(1, "Orange", 50, DateTime.Now.AddDays(10)));
    }
    catch (DuplicateItemException ex)
    {
      Console.WriteLine($"Duplicate Add Error: {ex.Message}");
    }

    // Try to remove a non-existent item
    manager.RemoveItemById(manager.GetElectronicsRepo(), 99);

    // Try to update with invalid quantity
    try
    {
      manager.GetElectronicsRepo().UpdateQuantity(1, -5);
    }
    catch (InvalidQuantityException ex)
    {
      Console.WriteLine($"Invalid Quantity Error: {ex.Message}");
    }
    catch (ItemNotFoundException ex)
    {
      Console.WriteLine($"Update Error: {ex.Message}");
    }
  }
}