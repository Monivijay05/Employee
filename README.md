# Employee Management System - ASP.NET Core MVC

This is a simple full Employee Management System built using:
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQLite Database
- Bootstrap UI
- Session-based Admin Login

## Features
- Admin Login
- Dashboard with summary cards
- Department CRUD
- Employee CRUD
- Employee search
- SQLite local database
- Seed sample data

## Default Login
- Username: `admin`
- Password: `Admin@123`

## How to Run
1. Open terminal in the project folder.
2. Restore packages:
   ```bash
   dotnet restore
   ```
3. Run the project:
   ```bash
   dotnet run
   ```
4. Open the URL shown in terminal.

## Notes
- Database file will be created automatically as `employee_management.db`.
- You can change admin username/password in `appsettings.json`.

## Project Modules
- `AccountController` - login/logout
- `HomeController` - dashboard
- `EmployeesController` - employee CRUD
- `DepartmentsController` - department CRUD
- `Data/DbSeeder.cs` - inserts sample data
