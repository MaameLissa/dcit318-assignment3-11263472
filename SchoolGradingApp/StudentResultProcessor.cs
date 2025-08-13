using System;
using System.Collections.Generic;
using System.IO;

public class StudentResultProcessor
{
  public List<Student> ReadStudentsFromFile(string inputFilePath)
  {
    var students = new List<Student>();
    using (StreamReader reader = new StreamReader(inputFilePath))
    {
      string? line;
      int lineNumber = 1;
      while ((line = reader.ReadLine()) != null)
      {
        var parts = line.Split(',');
        if (parts.Length != 3)
          throw new MissingFieldException($"Line {lineNumber}: Missing field(s). Line: \"{line}\"");
        try
        {
          int id = int.Parse(parts[0].Trim());
          string fullName = parts[1].Trim();
          if (string.IsNullOrEmpty(fullName))
            throw new MissingFieldException($"Line {lineNumber}: Full name is missing.");
          int score;
          if (!int.TryParse(parts[2].Trim(), out score))
            throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid score format. Line: \"{line}\"");
          students.Add(new Student(id, fullName, score));
        }
        catch (FormatException ex)
        {
          throw new InvalidScoreFormatException($"Line {lineNumber}: {ex.Message}");
        }
        lineNumber++;
      }
    }
    return students;
  }

  public void WriteReportToFile(List<Student> students, string outputFilePath)
  {
    using (StreamWriter writer = new StreamWriter(outputFilePath))
    {
      foreach (var student in students)
      {
        writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
      }
    }
  }
}