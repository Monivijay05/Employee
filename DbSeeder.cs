using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Departments.Any())
        {
            db.Departments.AddRange(
                new Department { Name = "Human Resources", Description = "Handles hiring and employee welfare" },
                new Department { Name = "IT", Description = "Manages software, hardware and support" },
                new Department { Name = "Finance", Description = "Handles accounts and payroll" }
            );
            db.SaveChanges();
        }

        if (!db.Employees.Any())
        {
            var hr = db.Departments.First(d => d.Name == "Human Resources").Id;
            var it = db.Departments.First(d => d.Name == "IT").Id;
            var finance = db.Departments.First(d => d.Name == "Finance").Id;

            db.Employees.AddRange(
                new Employee
                {
                    FullName = "Aarthi R",
                    Email = "aarthi@example.com",
                    Phone = "9876543210",
                    Position = "HR Executive",
                    Salary = 28000,
                    JoiningDate = new DateTime(2024, 6, 10),
                    DepartmentId = hr,
                    Address = "Chennai"
                },
                new Employee
                {
                    FullName = "Vikram S",
                    Email = "vikram@example.com",
                    Phone = "9123456780",
                    Position = "Software Developer",
                    Salary = 55000,
                    JoiningDate = new DateTime(2023, 11, 5),
                    DepartmentId = it,
                    Address = "Coimbatore"
                },
                new Employee
                {
                    FullName = "Nisha K",
                    Email = "nisha@example.com",
                    Phone = "9000011111",
                    Position = "Accountant",
                    Salary = 42000,
                    JoiningDate = new DateTime(2024, 1, 15),
                    DepartmentId = finance,
                    Address = "Madurai"
                }
            );
            db.SaveChanges();
        }
    }
}
