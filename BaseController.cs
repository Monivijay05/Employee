using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers;

public class BaseController : Controller
{
    protected bool IsLoggedIn()
    {
        return HttpContext.Session.GetString("IsLoggedIn") == "true";
    }

    protected IActionResult? RedirectToLoginIfNotAuthenticated()
    {
        if (!IsLoggedIn())
        {
            TempData["Error"] = "Please login to continue.";
            return RedirectToAction("Login", "Account");
        }

        return null;
    }
}
