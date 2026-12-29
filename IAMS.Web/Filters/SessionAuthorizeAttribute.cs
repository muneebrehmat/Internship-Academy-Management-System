using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace IAMS.Web.Filters;

// Sends a visitor to the login page when the session has no JWT.
public class SessionAuthorizeAttribute : ActionFilterAttribute
{
    public string? Roles { get; set; }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session;
        var role = session.GetString(SessionKeys.Role);
        var token = session.GetString(SessionKeys.Token);

        if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(token))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        if (string.IsNullOrEmpty(Roles))
        {
            return;
        }

        var allowed = Roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (!allowed.Contains(role))
        {
            context.Result = new RedirectToActionResult("Index", "Home", null);
        }
    }
}
