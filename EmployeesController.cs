using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers;

public class EmployeesController : BaseController
{
    private readonly AppDbContext _context;

    public EmployeesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string searchText = "")
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        var query = _context.Employees
            .Include(e => e.Department)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            query = query.Where(e =>
                e.FullName.Contains(searchText) ||
                e.Email.Contains(searchText) ||
                e.Position.Contains(searchText) ||
                (e.Department != null && e.Department.Name.Contains(searchText)));
        }

        ViewBag.SearchText = searchText;
        var employees = await query.OrderBy(e => e.FullName).ToListAsync();
        return View(employees);
    }

    public IActionResult Create()
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        LoadDepartments();
        return View(new Employee { JoiningDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Employee employee)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        if (!ModelState.IsValid)
        {
            LoadDepartments(employee.DepartmentId);
            return View(employee);
        }

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Employee added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        var employee = await _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) return NotFound();
        return View(employee);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return NotFound();
        LoadDepartments(employee.DepartmentId);
        return View(employee);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Employee employee)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        if (!ModelState.IsValid)
        {
            LoadDepartments(employee.DepartmentId);
            return View(employee);
        }

        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Employee updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        var employee = await _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) return NotFound();
        return View(employee);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return NotFound();

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Employee deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private void LoadDepartments(int selectedDepartmentId = 0)
    {
        ViewBag.Departments = _context.Departments
            .OrderBy(d => d.Name)
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name,
                Selected = d.Id == selectedDepartmentId
            }).ToList();
    }
}
