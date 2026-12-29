using System.Security.Claims;

namespace IAMS.Api.Common;

public static class UserClaims
{
    public static int UserId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(value))
        {
            throw new AppException("Please log in again.", 401);
        }

        return int.Parse(value);
    }

    public static int StudentId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("StudentId");
        if (string.IsNullOrEmpty(value))
        {
            throw new AppException("Student profile was not found.", 403);
        }

        return int.Parse(value);
    }

    public static int TeacherId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("TeacherId");
        if (string.IsNullOrEmpty(value))
        {
            throw new AppException("Teacher profile was not found.", 403);
        }

        return int.Parse(value);
    }
}
