
using System.Text.Json;
using SmartHealthcareApp.Models;

namespace SmartHealthcareApp.Services;

// Stores information used by the app
public class AppData
{
    // Keeps list of registered patients
    public List<Patient> Patients { get; set; } = new();

    // Keeps list of hospital departments
    public List<Department> Departments { get; set; } = new();
}

public static class JsonDataStore
{
    // Defines folder where application save data
    private static readonly string DataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SmartHealthcareApp");

    // Defines the name and location of JSON file used as database
    private static readonly string DataFile = Path.Combine(DataDirectory, "healthcare-data.json");

    // Format JSON file to make it easy to read
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    // Loads saved patient and department info
    public static AppData Load()
    {
        // Creates application data folder
        Directory.CreateDirectory(DataDirectory);

        // Creates sample records when the application is opened
        if (!File.Exists(DataFile))
        {
            var initial = CreateDemoData();
            Save(initial);
            return initial;
        }

        try
        {
            // Reads JSON file and converts its contents into application objects
            return JsonSerializer.Deserialize<AppData>(File.ReadAllText(DataFile), Options)
                   ?? CreateDemoData();
        }
        catch
        {
            // Uses sample data if saved file cannot be read
            return CreateDemoData();
        }
    }

    // Saves the current application info in the JSON file
    public static void Save(AppData data)
    {
        // Makes sure the folder exists before saving
        Directory.CreateDirectory(DataDirectory);

        // Converts application objects into JSON
        File.WriteAllText(DataFile, JsonSerializer.Serialize(data, Options));
    }

    // Creates sample patients and departments for testing the app
    private static AppData CreateDemoData()
    {
        
        var patient1 = new Patient
        {
            PatientId = 1001,
            FullName = "John Doe",
            DateOfBirth = new DateTime(1985, 4, 12),
            BloodGroup = "O+",
            Department = "Emergency",
            MedicalHistory = new() { "Demo record: previous hypertension" },
            Medications = new() { new Medication { Name = "Example medication", Dosage = "As prescribed" } },
            VitalSigns = new() { new VitalReading { TemperatureC = 36.8, HeartRateBpm = 75, Systolic = 120, Diastolic = 80, RecordedAt = DateTime.Now.AddMinutes(-15) } }
        };

        var patient2 = new Patient
        {
            PatientId = 1002,
            FullName = "Mark Kazembe",
            DateOfBirth = new DateTime(1992, 8, 3),
            BloodGroup = "A+",
            Department = "Cardiology",
            MedicalHistory = new() { "Demo record: routine cardiac review" },
            VitalSigns = new() { new VitalReading { TemperatureC = 37.0, HeartRateBpm = 82, Systolic = 118, Diastolic = 76, RecordedAt = DateTime.Now.AddMinutes(-8) } }
        };

    
        var patient3 = new Patient
        {
            PatientId = 1003,
            FullName = "Patrick Lee",
            DateOfBirth = new DateTime(1978, 1, 25),
            BloodGroup = "B+",
            Department = "Laboratory",
            MedicalHistory = new() { "Demo record: sample collection" }
        };

      
        var emergency = new Department { Name = "Emergency", PatientIds = new() { 1001 } };

       
        var cardiology = new Department { Name = "Cardiology", PatientIds = new() { 1002 } };

     
        var laboratory = new Department { Name = "Laboratory", PatientIds = new() { 1003 } };

       
        var outpatient = new Department { Name = "Outpatient", SubDepartments = new() { cardiology, laboratory } };

        
        var hospital = new Department { Name = "Main Hospital", SubDepartments = new() { emergency, outpatient } };

        // Returns all sample patients and hospital department structure
        return new AppData
        {
            Patients = new() { patient1, patient2, patient3 },
            Departments = new() { hospital }
        };
    }
}
