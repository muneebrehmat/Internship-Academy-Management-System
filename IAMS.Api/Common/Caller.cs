using System.Security.Claims;
using IAMS.Api.Common;

namespace IAMS.Api.Common;

public static class Caller
{
    public static (int? StudentId, int? TeacherId, bool IsAdmin) From(ClaimsPrincipal user)
    {
        var isAdmin = user.IsInRole("Admin");
        int? studentId = user.IsInRole("Student") ? UserClaims.StudentId(user) : null;
        int? teacherId = user.IsInRole("Teacher") ? UserClaims.TeacherId(user) : null;
        return (studentId, teacherId, isAdmin);
    }
}
