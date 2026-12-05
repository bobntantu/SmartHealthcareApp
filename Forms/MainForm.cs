
using SmartHealthcareApp.Models;
using SmartHealthcareApp.Services;

namespace SmartHealthcareApp.Forms;

// Main window of the application
public class MainForm : Form
{

    // Initialize variables and interface components

   
    private readonly AppData _data;
  
    private readonly DataGridView _patientsGrid = new();
    
    private readonly DataGridView _vitalsGrid = new();
   
    private readonly DataGridView _medicationsGrid = new();
   
    private readonly TextBox _searchBox = new();
  
    private readonly Label _patientSummary = new();
   
    private readonly TreeView _departmentTree = new();
  
    private readonly Label _departmentCount = new();
   
    private Patient? _selectedPatient;

  
    public MainForm()
    {
        _data = JsonDataStore.Load();

        Text = "Smart Healthcare Patient Management System";
        Width = 1180;
        Height = 760;
        MinimumSize = new Size(950, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9F);

        // Builds the interface and displays records
        BuildInterface();
        RefreshPatients();
        RefreshDepartments();
    }

    // Creates the main window 
    private void BuildInterface()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(12) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Creates application heading
        var header = new Panel { Dock = DockStyle.Fill };
        header.Controls.Add(new Label
        {
            Text = "SMART HEALTHCARE  |  PATIENT MANAGEMENT",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(4, 12)
        });
        header.Controls.Add(new Label
        {
            Text = "Educational demonstration using C# objects, collections, JSON storage and recursion",
            ForeColor = Color.DimGray,
            AutoSize = true,
            Location = new Point(6, 40)
        });

        // Creates tabs for patient and departments
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var patientsTab = new TabPage("Patients & Vital Signs");
        var departmentsTab = new TabPage("Departments & Recursion");

        BuildPatientsTab(patientsTab);
        BuildDepartmentsTab(departmentsTab);

        tabs.TabPages.Add(patientsTab);
        tabs.TabPages.Add(departmentsTab);

        root.Controls.Add(header, 0, 0);
        root.Controls.Add(tabs, 0, 1);
        Controls.Add(root);
    }

    // Builds patient screen 
    private void BuildPatientsTab(TabPage tab)
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(8) };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 52));

        // Creates the toolbar 
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
        _searchBox.Width = 240;
        _searchBox.PlaceholderText = "Search by patient ID or name";

        // Refreshes patient list
        _searchBox.TextChanged += (_, _) => RefreshPatients();

        toolbar.Controls.Add(_searchBox);
        toolbar.Controls.Add(MakeButton("Add patient", (_, _) => AddPatient()));
        toolbar.Controls.Add(MakeButton("Refresh", (_, _) => RefreshPatients()));

        // Sets up patient table
        ConfigureGrid(_patientsGrid);
        _patientsGrid.Columns.Add("Id", "Patient ID");
        _patientsGrid.Columns.Add("Name", "Full name");
        _patientsGrid.Columns.Add("Dob", "Date of birth");
        _patientsGrid.Columns.Add("Blood", "Blood group");
        _patientsGrid.Columns.Add("Department", "Department");

        // Loads selected patient's information
        _patientsGrid.SelectionChanged += (_, _) => SelectPatientFromGrid();

        // Creates layout for vital signs, medications and patient details
        var details = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(0, 8, 0, 0) };
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        details.RowStyles.Add(new RowStyle(SizeType.Percent, 82));
        details.RowStyles.Add(new RowStyle(SizeType.Percent, 18));

        // Creates vital signs panel
        var vitalsPanel = BuildDataPanel("Vital signs", _vitalsGrid,
            MakeButton("Add vital reading", (_, _) => AddVitalReading()));
        _vitalsGrid.Columns.Add("Temperature", "Temp (°C)");
        _vitalsGrid.Columns.Add("HeartRate", "Heart rate (bpm)");
        _vitalsGrid.Columns.Add("BloodPressure", "Blood pressure");
        _vitalsGrid.Columns.Add("Recorded", "Recorded at");

        // Creates medication panel
        var medicationPanel = BuildDataPanel("Medications and patient information", _medicationsGrid,
            MakeButton("Add medication", (_, _) => AddMedication()));
        _medicationsGrid.Columns.Add("Medication", "Medication");
        _medicationsGrid.Columns.Add("Dosage", "Dosage");
        _medicationsGrid.Columns.Add("Start", "Start date");

        // Prepares label for patient information
        _patientSummary.AutoSize = true;
        _patientSummary.Padding = new Padding(8);
        _patientSummary.Dock = DockStyle.Fill;

        // Adds panels to the patient screen
        details.Controls.Add(vitalsPanel, 0, 0);
        details.Controls.Add(medicationPanel, 1, 0);
        details.Controls.Add(_patientSummary, 0, 1);
        details.SetColumnSpan(_patientSummary, 2);

        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(_patientsGrid, 0, 1);
        layout.Controls.Add(details, 0, 2);
        tab.Controls.Add(layout);
    }

    // Creates reusable panel
    private Control BuildDataPanel(string title, DataGridView grid, Control actionButton)
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(4) };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        panel.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true }, 0, 0);

        ConfigureGrid(grid);
        panel.Controls.Add(grid, 0, 1);

        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill };
        footer.Controls.Add(actionButton);
        panel.Controls.Add(footer, 0, 2);

        return panel;
    }

    // Builds screen to displays the hospital department hierarchy
    private void BuildDepartmentsTab(TabPage tab)
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(14) };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        layout.Controls.Add(new Label
        {
            Text = "Department hierarchy: select a department to inspect its nested structure.",
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        }, 0, 0);

      
        _departmentTree.Dock = DockStyle.Fill;
        _departmentTree.Font = new Font("Segoe UI", 10);
        layout.Controls.Add(_departmentTree, 0, 1);

        // Displays total number of patients 
        _departmentCount.Text = "Total patients across all departments: 0";
        _departmentCount.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        layout.Controls.Add(_departmentCount, 0, 2);

        tab.Controls.Add(layout);
    }

   
    private static void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
    }

    // Creates button and connects it to the action
    private static Button MakeButton(string text, EventHandler action)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 30, Padding = new Padding(8, 2, 8, 2) };
        button.Click += action;
        return button;
    }

    // Displays patients or filters the list
    private void RefreshPatients()
    {
        var query = _searchBox.Text.Trim();

        // Searches patient collection by ID or name
        var filtered = _data.Patients.Where(p =>
            string.IsNullOrWhiteSpace(query) ||
            p.PatientId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
            p.FullName.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        // Clears table before displaying matching records
        _patientsGrid.Rows.Clear();

        foreach (var p in filtered)
            _patientsGrid.Rows.Add(p.PatientId, p.FullName, p.DateOfBirth.ToShortDateString(), p.BloodGroup, p.Department);

        // Selects first patient when records available
        if (_patientsGrid.Rows.Count > 0)
            _patientsGrid.Rows[0].Selected = true;
        else
            ClearPatientDetails();
    }

    // Finds patient selected in the table using their unique ID
    private void SelectPatientFromGrid()
    {
        if (_patientsGrid.SelectedRows.Count == 0) return;
        if (!int.TryParse(Convert.ToString(_patientsGrid.SelectedRows[0].Cells["Id"].Value), out var id)) return;

        _selectedPatient = _data.Patients.FirstOrDefault(p => p.PatientId == id);
        RefreshPatientDetails();
    }

    // Displays medical history, medications and vital signs of selected patient
    private void RefreshPatientDetails()
    {
        if (_selectedPatient is null) { ClearPatientDetails(); return; }

        // Displays vital readings from newest to the oldest
        _vitalsGrid.Rows.Clear();
        foreach (var v in _selectedPatient.VitalSigns.OrderByDescending(v => v.RecordedAt))
            _vitalsGrid.Rows.Add(v.TemperatureC.ToString("0.0"), v.HeartRateBpm, $"{v.Systolic}/{v.Diastolic}", v.RecordedAt.ToString("g"));

        // Displays medications associated with patient
        _medicationsGrid.Rows.Clear();
        foreach (var m in _selectedPatient.Medications)
            _medicationsGrid.Rows.Add(m.Name, m.Dosage, m.StartDate.ToShortDateString());

        // Prepares medical history for display
        var history = _selectedPatient.MedicalHistory.Count == 0
            ? "No medical history entered"
            : string.Join("; ", _selectedPatient.MedicalHistory);

        _patientSummary.Text = $"Patient: {_selectedPatient.FullName}\nDOB: {_selectedPatient.DateOfBirth:d}\nHistory: {history}";
    }

    // Clears patient details if no patient selected
    private void ClearPatientDetails()
    {
        _selectedPatient = null;
        _vitalsGrid.Rows.Clear();
        _medicationsGrid.Rows.Clear();
        _patientSummary.Text = "Select a patient to view their details.";
    }

    // Registers a new patient 
    private void AddPatient()
    {
       
        using var dialog = new InputDialog("Register patient",
            ("Patient ID", "id", ""),
            ("Full name", "name", ""),
            ("Date of birth (yyyy-mm-dd)", "dob", "2000-01-01"),
            ("Blood group", "blood", "Unknown"),
            ("Department", "department", "General"));

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var v = dialog.Values;

       
        if (!int.TryParse(v["id"], out var id) || id <= 0 || _data.Patients.Any(p => p.PatientId == id) ||
            string.IsNullOrWhiteSpace(v["name"]) || !DateTime.TryParse(v["dob"], out var dob))
        {
            MessageBox.Show(this, "Enter a unique positive patient ID, a name and a valid date of birth.", "Invalid patient details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

      
        var patient = new Patient { PatientId = id, FullName = v["name"], DateOfBirth = dob, BloodGroup = v["blood"], Department = v["department"] };

        
        _data.Patients.Add(patient);
        AddPatientToDepartment(patient);

       
        SaveAndRefresh();
    }

    // Adds new vital reading to selected patient's record.
    private void AddVitalReading()
    {
        if (_selectedPatient is null) { MessageBox.Show(this, "Select a patient first."); return; }

        // Collects latest temperature, heart rate and blood pressure
        using var dialog = new InputDialog("Add vital reading",
            ("Temperature °C", "temperature", "36.8"),
            ("Heart rate bpm", "heart", "75"),
            ("Systolic pressure", "systolic", "120"),
            ("Diastolic pressure", "diastolic", "80"));

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var v = dialog.Values;

        // Checks if entered measurements contain valid numeric values
        if (!double.TryParse(v["temperature"], out var temp) || !int.TryParse(v["heart"], out var heart) ||
            !int.TryParse(v["systolic"], out var sys) || !int.TryParse(v["diastolic"], out var dia) ||
            temp < 25 || temp > 45 || heart < 1 || heart > 300 || sys < 1 || dia < 1)
        {
            MessageBox.Show(this, "Enter valid numeric readings. Temperature must be between 25 and 45 °C.", "Invalid reading", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Adds new reading to the patient's collection
        _selectedPatient.VitalSigns.Add(new VitalReading { TemperatureC = temp, HeartRateBpm = heart, Systolic = sys, Diastolic = dia, RecordedAt = DateTime.Now });

        SaveAndRefresh();
    }

    // Adds medication to patient's record
    private void AddMedication()
    {
        if (_selectedPatient is null) { MessageBox.Show(this, "Select a patient first."); return; }

        // Collects medication name and dosage
        using var dialog = new InputDialog("Add medication",
            ("Medication name", "name", ""),
            ("Dosage", "dosage", ""));

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var v = dialog.Values;

        // Checks if both medication fields have been completed
        if (string.IsNullOrWhiteSpace(v["name"]) || string.IsNullOrWhiteSpace(v["dosage"]))
        {
            MessageBox.Show(this, "Enter both medication name and dosage.");
            return;
        }

        // Creates medication object and adds it to patient's collection
        _selectedPatient.Medications.Add(new Medication { Name = v["name"], Dosage = v["dosage"], StartDate = DateTime.Today });

        SaveAndRefresh();
    }

    // Assigns new patient to correct department
    private void AddPatientToDepartment(Patient patient)
    {
        // Searches for the patient's department
        var department = FindDepartment(_data.Departments, patient.Department);

        // Creates new department if it does not exist
        if (department is null)
        {
            department = new Department { Name = patient.Department };

            if (_data.Departments.Count == 0)
                _data.Departments.Add(new Department { Name = "Main Hospital", SubDepartments = new() { department } });
            else
                _data.Departments[0].SubDepartments.Add(department);
        }

        // Adds patient ID if not exist
        if (!department.PatientIds.Contains(patient.PatientId))
            department.PatientIds.Add(patient.PatientId);
    }

    // Searches through the department hierarchy 
    private static Department? FindDepartment(IEnumerable<Department> departments, string name)
    {
        foreach (var department in departments)
        {
            if (department.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return department;

            // Searches subdepartments using the same method.
            var found = FindDepartment(department.SubDepartments, name);

            if (found is not null) return found;
        }

        return null;
    }

    // Recursive method that counts patients in department and all nested departments
    private int CountPatientsRecursively(Department department)
    {
       
        int total = department.PatientIds.Count;

        // Calls same method for each subdepartment
        foreach (var child in department.SubDepartments)
            total += CountPatientsRecursively(child);

        return total;
    }

    // Updates the department tree 
    private void RefreshDepartments()
    {
        _departmentTree.Nodes.Clear();
        int total = 0;

        foreach (var department in _data.Departments)
        {
            // Builds department tree
            _departmentTree.Nodes.Add(BuildDepartmentNode(department));

            // Uses recursion to count patients
            total += CountPatientsRecursively(department);
        }

        // Expands the tree 
        _departmentTree.ExpandAll();

        _departmentCount.Text = $"Total patients across all departments (recursive count): {total}";
    }

    // Creates tree node for a department and adds its subdepartments
    private static TreeNode BuildDepartmentNode(Department department)
    {
        var node = new TreeNode($"{department.Name} ({department.PatientIds.Count} direct patients)");

       
        foreach (var child in department.SubDepartments)
            node.Nodes.Add(BuildDepartmentNode(child));

        return node;
    }

    // Saves updated information and refreshes screen
    private void SaveAndRefresh()
    {
        JsonDataStore.Save(_data);

        RefreshPatients();
        RefreshDepartments();

       
        if (_selectedPatient is not null)
        {
            var row = _patientsGrid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => Convert.ToInt32(r.Cells["Id"].Value) == _selectedPatient.PatientId);

            if (row is not null) row.Selected = true;

            RefreshPatientDetails();
        }
    }
}
