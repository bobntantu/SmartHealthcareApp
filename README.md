# Smart Healthcare Patient Management System

A small Windows Forms desktop application built with C# and .NET 8 for the Unit 4 programming assignment. It demonstrates object-oriented data modelling, mutable collections, patient record search and updates, JSON persistence, nested department objects, and recursive processing.

## Requirements
- Windows 10 or Windows 11
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET 8 SDK

## Open and run
1. Extract the ZIP file.
2. Open `SmartHealthcareApp.csproj` in Visual Studio 2022.
3. Allow Visual Studio to restore/build the project.
4. Press **F5** or **Ctrl+F5**.

The first run creates demonstration records with clearly marked `(Demo)` names. These are fictitious records for learning and screenshots, not real patient information. The app saves changes as JSON under the current Windows user's Local Application Data folder: `%LOCALAPPDATA%\SmartHealthcareApp\healthcare-data.json`.

## Features
- Register patients and search by patient ID or name.
- View patient details, medical history, medications and vital-sign readings.
- Add new vital-sign readings without deleting earlier readings.
- Add medication records.
- Browse a nested department hierarchy.
- Count patients across nested departments using recursion.
- Save application data locally as JSON.

## Assignment mapping
- **Question 1:** `Models/Patient.cs`, `Models/Medication.cs`, `Models/VitalReading.cs` and the patient screen demonstrate data objects and collections.
- **Question 2:** `MainForm.cs` demonstrates patient search, validated updates and record retrieval; `JsonDataStore.cs` demonstrates persistence.
- **Question 3:** `Models/Department.cs` and `CountPatientsRecursively` in `Forms/MainForm.cs` demonstrate nested objects and recursion.

## Important limitation
This is an educational prototype, not a production healthcare system. It does not include user authentication, role-based authorization, encryption, audit logging, database transactions, medical-device integration or clinical decision support. Do not enter real patient data.
