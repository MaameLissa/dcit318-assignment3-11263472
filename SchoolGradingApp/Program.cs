using System;
using System.Collections.Generic;
using System.IO;

public class Program
{
  public static void Main()
  {
    string inputFilePath = "students.txt";
    string outputFilePath = "report.txt";

    try
    {
      var processor = new StudentResultProcessor();
      List<Student> students = processor.ReadStudentsFromFile(inputFilePath);
      processor.WriteReportToFile(students, outputFilePath);
      Console.WriteLine("Report generated successfully!");
    }
    catch (FileNotFoundException)
    {
      Console.WriteLine("Error: Input file not found.");
    }
    catch (InvalidScoreFormatException ex)
    {
      Console.WriteLine("Score Format Error: " + ex.Message);
    }
    catch (MissingFieldException ex)
    {
      Console.WriteLine("Missing Field Error: " + ex.Message);
    }
    catch (Exception ex)
    {
      Console.WriteLine("Unexpected Error: " + ex.Message);
    }
  }
}