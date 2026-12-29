using IAMS.Web.Models;
using IAMS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace IAMS.Web.Controllers;

public class HomeController : Controller
{
    private readonly IamsApiClient _api;

    public HomeController(IamsApiClient api)
    {
        _api = api;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Verify()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Verify(string code)
    {
        ViewData["Code"] = code;
        if (string.IsNullOrWhiteSpace(code))
        {
            TempData["Error"] = "Enter an Internship ID.";
            return View();
        }

        var result = await _api.GetAsync<VerifyResult>($"api/certificates/verify/{Uri.EscapeDataString(code.Trim())}");
        if (!result.Ok)
        {
            TempData["Error"] = result.Error ?? "No certificate was found.";
            return View();
        }

        return View(result.Data);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
