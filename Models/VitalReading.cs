namespace SmartHealthcareApp.Models;

public class VitalReading
{
    public double TemperatureC { get; set; }
    public int HeartRateBpm { get; set; }
    public int Systolic { get; set; }
    public int Diastolic { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.Now;
}
