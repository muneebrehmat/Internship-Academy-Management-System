using IAMS.Web.Models;
using IAMS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace IAMS.Web.Controllers;

public class AccountController : Controller
{
    private readonly IamsApiClient _api;

    public AccountController(IamsApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public IActionResult Login()
    {
        var role = HttpContext.Session.GetString(SessionKeys.Role);
        if (!string.IsNullOrEmpty(role))
        {
            return RedirectToDashboard(role);
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(string.Empty, "Email and password are required.");
            return View(model);
        }

        var result = await _api.PostAsync<AuthResponse>("api/auth/login", new
        {
            model.Email,
            model.Password
        });

        if (!result.Ok || result.Data == null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Login failed.");
            return View(model);
        }

        SaveSession(result.Data);
        return RedirectToDashboard(result.Data.Role);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.FullName) || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(string.Empty, "Name, email, and password are required.");
            return View(model);
        }

        if (model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError(string.Empty, "Passwords do not match.");
            return View(model);
        }

        var result = await _api.PostAsync<AuthResponse>("api/auth/register", new
        {
            model.FullName,
            model.Email,
            model.Password,
            model.PhoneNumber
        });

        if (!result.Ok || result.Data == null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Sign up failed.");
            return View(model);
        }

        SaveSession(result.Data);
        return RedirectToDashboard(result.Data.Role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    private void SaveSession(AuthResponse auth)
    {
        HttpContext.Session.SetString(SessionKeys.Token, auth.Token);
        HttpContext.Session.SetString(SessionKeys.Role, auth.Role);
        HttpContext.Session.SetString(SessionKeys.FullName, auth.FullName);
        HttpContext.Session.SetString(SessionKeys.Email, auth.Email);
    }

    private IActionResult RedirectToDashboard(string role)
    {
        if (role == "Admin")
        {
            return RedirectToAction("Dashboard", "Admin");
        }

        if (role == "Teacher")
        {
            return RedirectToAction("Dashboard", "Teacher");
        }

        return RedirectToAction("Dashboard", "Student");
    }
}
