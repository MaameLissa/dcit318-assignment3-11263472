using System;
using System.Collections.Generic;
using System.Linq;

public class HealthSystemApp
{
  private Repository<Patient> _patientRepo = new();
  private Repository<Prescription> _prescriptionRepo = new();
  private Dictionary<int, List<Prescription>> _prescriptionMap = new();

  public void SeedData()
  {
    _patientRepo.Add(new Patient(1, "Alice Johnson", 30, "Female"));
    _patientRepo.Add(new Patient(2, "Bob Smith", 45, "Male"));
    _patientRepo.Add(new Patient(3, "Charlie Lee", 50, "Male"));

    _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin", DateTime.Now.AddDays(-10)));
    _prescriptionRepo.Add(new Prescription(2, 1, "Ibuprofen", DateTime.Now.AddDays(-5)));
    _prescriptionRepo.Add(new Prescription(3, 2, "Metformin", DateTime.Now.AddDays(-12)));
    _prescriptionRepo.Add(new Prescription(4, 3, "Atorvastatin", DateTime.Now.AddDays(-2)));
    _prescriptionRepo.Add(new Prescription(5, 2, "Lisinopril", DateTime.Now.AddDays(-1)));
  }

  public void BuildPrescriptionMap()
  {
    _prescriptionMap.Clear();
    foreach (var p in _prescriptionRepo.GetAll())
    {
      if (!_prescriptionMap.ContainsKey(p.PatientId))
        _prescriptionMap[p.PatientId] = new List<Prescription>();
      _prescriptionMap[p.PatientId].Add(p);
    }
  }

  public List<Prescription> GetPrescriptionsByPatientId(int patientId)
  {
    return _prescriptionMap.TryGetValue(patientId, out var prescriptions)
        ? prescriptions
        : new List<Prescription>();
  }

  public void PrintAllPatients()
  {
    Console.WriteLine("Patients:");
    foreach (var patient in _patientRepo.GetAll())
    {
      Console.WriteLine($"ID: {patient.Id}, Name: {patient.Name}, Age: {patient.Age}, Gender: {patient.Gender}");
    }
  }

  public void PrintPrescriptionsForPatient(int patientId)
  {
    var patient = _patientRepo.GetById(p => p.Id == patientId);
    if (patient == null)
    {
      Console.WriteLine("Patient not found.");
      return;
    }

    var prescriptions = GetPrescriptionsByPatientId(patientId);
    Console.WriteLine($"Prescriptions for {patient.Name}:");
    if (prescriptions.Count == 0)
    {
      Console.WriteLine("  None.");
    }
    else
    {
      foreach (var pr in prescriptions)
      {
        Console.WriteLine($"  [{pr.Id}] {pr.MedicationName} - Issued: {pr.DateIssued:yyyy-MM-dd}");
      }
    }
  }
}