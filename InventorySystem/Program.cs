using System;

public class Program
{
  public static void Main()
  {
    string filePath = "inventory.json";
    var app = new InventoryApp(filePath);

    Console.WriteLine("Seeding sample data...");
    app.SeedSampleData();

    Console.WriteLine("Saving data to file...");
    app.SaveData();

    Console.WriteLine("Clearing in-memory log to simulate a fresh session...");
    app.ClearMemory();

    Console.WriteLine("Loading data from file...");
    app.LoadData();

    Console.WriteLine("Printing all items after loading:");
    app.PrintAllItems();
  }
}