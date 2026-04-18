using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers;

public class DepartmentsController : BaseController
{
    private readonly AppDbContext _context;

    public DepartmentsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        var departments = await _context.Departments
            .Include(d => d.Employees)
            .OrderBy(d => d.Name)
            .ToListAsync();
        return View(departments);
    }

    public IActionResult Create()
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;
        return View(new Department());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department department)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        if (!ModelState.IsValid)
        {
            return View(department);
        }

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Department created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        var department = await _context.Departments.FindAsync(id);
        if (department == null) return NotFound();
        return View(department);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Department department)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        if (!ModelState.IsValid)
        {
            return View(department);
        }

        _context.Departments.Update(department);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Department updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        var department = await _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (department == null) return NotFound();
        return View(department);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var redirect = RedirectToLoginIfNotAuthenticated();
        if (redirect != null) return redirect;

        var department = await _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (department == null) return NotFound();

        if (department.Employees.Any())
        {
            TempData["Error"] = "Cannot delete a department that has employees.";
            return RedirectToAction(nameof(Index));
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Department deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
