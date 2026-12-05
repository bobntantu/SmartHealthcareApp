namespace SmartHealthcareApp.Models;

public class Patient
{
    public int PatientId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; } = DateTime.Today;
    public string BloodGroup { get; set; } = "Unknown";
    public string Department { get; set; } = "General";
    public List<string> MedicalHistory { get; set; } = new();
    public List<Medication> Medications { get; set; } = new();
    public List<VitalReading> VitalSigns { get; set; } = new();
}
