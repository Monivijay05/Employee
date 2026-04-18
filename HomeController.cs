using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers;

public class HomeController : BaseController
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        var employees = _context.Employees.AsNoTracking();
        var model = new DashboardViewModel
        {
            TotalEmployees = employees.Count(),
            TotalDepartments = _context.Departments.Count(),
            TotalSalary = employees.Any() ? employees.Sum(e => e.Salary) : 0,
            AverageSalary = employees.Any() ? employees.Average(e => e.Salary) : 0
        };

        return View(model);
    }

    public IActionResult Error()
    {
        return View();
    }
}
