using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class InventoryLogger<T> where T : IInventoryEntity
{
  private List<T> _log = new List<T>();
  private readonly string _filePath;

  public InventoryLogger(string filePath)
  {
    _filePath = filePath;
  }

  public void Add(T item)
  {
    _log.Add(item);
  }

  public List<T> GetAll()
  {
    return new List<T>(_log);
  }

  public void SaveToFile()
  {
    try
    {
      var options = new JsonSerializerOptions { WriteIndented = true };
      using (var stream = new FileStream(_filePath, FileMode.Create))
      {
        JsonSerializer.Serialize(stream, _log, options);
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine("Error saving inventory log to file: " + ex.Message);
    }
  }

  public void LoadFromFile()
  {
    try
    {
      if (!File.Exists(_filePath))
      {
        Console.WriteLine("No data file found. Starting with an empty log.");
        _log = new List<T>();
        return;
      }
      using (var stream = new FileStream(_filePath, FileMode.Open))
      {
        _log = JsonSerializer.Deserialize<List<T>>(stream) ?? new List<T>();
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine("Error loading inventory log from file: " + ex.Message);
      _log = new List<T>();
    }
  }

  public void Clear()
  {
    _log.Clear();
  }
}