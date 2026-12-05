namespace SmartHealthcareApp.Models;

// Departments can contain nested departments. Patient IDs avoid duplicating
// complete Patient objects inside the department hierarchy.
public class Department
{
    public string Name { get; set; } = string.Empty;
    public List<int> PatientIds { get; set; } = new();
    public List<Department> SubDepartments { get; set; } = new();
}
