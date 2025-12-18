# Student Housing Management System

## Project Description
The Student Housing Management System is a desktop application developed using **C# Windows Forms** and **Entity Framework 6 (Database-First)**.  
The system is designed to manage student housing operations efficiently, including student records, room assignments, employees, financial transactions, and requests or complaints.

---

## Features
- Student management
- Room and building management
- Employee management
- Financial transactions tracking
- Requests and complaints management
- Reports generation
- Secure sign-in and sign-up system

---

## Technologies Used
- C# (.NET Framework)
- Windows Forms
- Entity Framework 6 (Database-First)
- SQL Server / LocalDB
- NuGet Packages

---

## Requirements
- Visual Studio 2019 or later
- .NET Framework 4.7.2 (or compatible)
- SQL Server or SQL Server LocalDB
- Internet connection (for NuGet package restore)

---

## How to Run the Project
3. Restore NuGet packages if prompted.
4. Create the database:
- Open the SQL script located at:
  ```
  Database/HousingDB.sql
  ```
- Execute the script in SQL Server Management Studio to create the database and tables.
5. Run the project using **F5**.

---

## Database Configuration
- This project uses **Database-First** approach.
- The database structure is defined in:
- `Model1.edmx`
- Entity classes and DbContext are auto-generated using T4 templates.
- Database creation script is provided to ensure portability.

---

## Important Files and Folders
- `StudentHousingMangemnt.sln` – Solution file
- `Model1.edmx` – Entity Framework data model
- `Model1.tt` & `Model1.Context.tt` – T4 templates
- `App.config` – Application configuration
- `Database/HousingDB.sql` – SQL script to create the database
- `Forms/` – Application UI forms
- `Models/` – Entity classes

---

## Project Structure
StudentHousingManagement/
│
├── StudentHousingMangemnt.sln
├── StudentHousingMangemnt/
│ ├── Forms/
│ ├── Models/
│ ├── Services/
│ ├── Properties/
│ ├── Model1.edmx
│ ├── Model1.tt
│ ├── Model1.Context.tt
│ ├── App.config
│ └── Program.cs
│
├── Database/
│ └── HousingDB.sql
│
├── Docs/
│
├── README.md
└── .gitignore



---

## Excluded Files
The following files and folders are excluded from the repository:
- `bin/`
- `obj/`
- `.vs/`
- `*.user`
- `*.suo`
- `*.pdb`
- `*.mdf`
- `*.ldf`

---

## Team Members
1. **Hussein Faisal ALi** – Project Manager & Lead Developer  
2. **Hussam ahmed** – Database Designer & Backend Developer  
3. **Aousan** – UI/UX & Frontend Developer  
4. **Hamza fahd** – Quality Assurance & Tester  
5. **Abdooulrahman Tahir** – Documentation & Support  

---

## Notes
- Make sure SQL Server or LocalDB is running before launching the application.
- The project is intended for educational and academic purposes.
- This repository does not include compiled files or local database files.

---

## License
This project is developed for educational purposes and can be modified or extended freely.

1. Clone or download the repository.
2. Open the solution file in Visual Studio:

