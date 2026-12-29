using IAMS.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace IAMS.Web;

public static class ControllerExtensions
{
    public static IActionResult? RedirectToLoginIfNeeded<T>(this Controller controller, ApiResponse<T> result)
    {
        if (!result.Unauthorized)
        {
            return null;
        }

        controller.HttpContext.Session.Clear();
        return new RedirectToActionResult("Login", "Account", null);
    }
}
