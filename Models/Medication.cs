namespace SmartHealthcareApp.Models;

public class Medication
{
    public string Name { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public DateTime StartDate { get; set; } = DateTime.Today;
}
