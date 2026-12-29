using IAMS.Web.Filters;
using IAMS.Web.Models;
using IAMS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace IAMS.Web.Controllers;

[SessionAuthorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IamsApiClient _api;

    public AdminController(IamsApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Dashboard()
    {
        var result = await _api.GetAsync<AdminDashboard>("api/dashboard/admin");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        if (!result.Ok)
        {
            TempData["Error"] = result.Error;
        }

        return View(result.Data ?? new AdminDashboard());
    }

    public async Task<IActionResult> Students()
    {
        var result = await _api.GetAsync<List<StudentRow>>("api/students");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        return View(result.Data ?? new List<StudentRow>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStudent(int id, bool isActive)
    {
        return await Toggle($"api/students/{id}/status", isActive, nameof(Students), "Student status updated.");
    }

    public async Task<IActionResult> Teachers()
    {
        var result = await _api.GetAsync<List<TeacherRow>>("api/teachers");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        return View(result.Data ?? new List<TeacherRow>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTeacher(CreateTeacherViewModel model)
    {
        var result = await _api.PostAsync("api/teachers", model);
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Teacher account created." : result.Error;
        return RedirectToAction(nameof(Teachers));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleTeacher(int id, bool isActive)
    {
        return await Toggle($"api/teachers/{id}/status", isActive, nameof(Teachers), "Teacher status updated.");
    }

    public async Task<IActionResult> Fields()
    {
        var result = await _api.GetAsync<List<FieldRow>>("api/internship-fields");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        return View(result.Data ?? new List<FieldRow>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveField(SaveFieldViewModel model)
    {
        var body = new { model.Name, model.Description };
        var result = model.Id == 0
            ? await _api.PostAsync("api/internship-fields", body)
            : await _api.PutAsync($"api/internship-fields/{model.Id}", body);
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Internship field saved." : result.Error;
        return RedirectToAction(nameof(Fields));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleField(int id, bool isActive)
    {
        return await Toggle($"api/internship-fields/{id}/status", isActive, nameof(Fields), "Field status updated.");
    }

    public async Task<IActionResult> Applications()
    {
        var result = await _api.GetAsync<List<ApplicationRow>>("api/internship-applications");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        return View(result.Data ?? new List<ApplicationRow>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? remarks)
    {
        var result = await _api.PutAsync($"api/internship-applications/{id}/approve", new { remarks });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Application approved." : result.Error;
        return RedirectToAction(nameof(Applications));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string remarks)
    {
        var result = await _api.PutAsync($"api/internship-applications/{id}/reject", new { remarks });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Application rejected." : result.Error;
        return RedirectToAction(nameof(Applications));
    }

    public async Task<IActionResult> Tasks(int id)
    {
        var applications = await _api.GetAsync<List<ApplicationRow>>("api/internship-applications");
        var redirect = this.RedirectToLoginIfNeeded(applications);
        if (redirect != null)
        {
            return redirect;
        }

        var tasks = await _api.GetAsync<List<TaskRow>>($"api/internship-applications/{id}/tasks");
        return View(new ApplicationTasksPage
        {
            Application = applications.Data?.FirstOrDefault(item => item.Id == id),
            Tasks = tasks.Data ?? new List<TaskRow>(),
            Form = new AssignTasksViewModel { ApplicationId = id }
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignTasks(AssignTasksViewModel model)
    {
        var result = await _api.PostAsync($"api/internship-applications/{model.ApplicationId}/tasks", new { model.Tasks });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Three tasks assigned." : result.Error;
        return RedirectToAction(nameof(Tasks), new { id = model.ApplicationId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewTask(ReviewViewModel model)
    {
        var result = await _api.PutAsync($"api/internship-tasks/{model.TaskId}/review", new
        {
            model.Accept,
            model.Remarks
        });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Submission reviewed." : result.Error;
        return RedirectToAction(nameof(Tasks), new { id = model.ApplicationId });
    }

    public async Task<IActionResult> Courses()
    {
        var courses = await _api.GetAsync<List<CourseRow>>("api/courses");
        var redirect = this.RedirectToLoginIfNeeded(courses);
        if (redirect != null)
        {
            return redirect;
        }

        var teachers = await _api.GetAsync<List<TeacherRow>>("api/teachers");
        return View(new AdminCoursesPage
        {
            Courses = courses.Data ?? new List<CourseRow>(),
            Teachers = teachers.Data ?? new List<TeacherRow>()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCourse(SaveCourseViewModel model)
    {
        var body = new { model.Title, model.Description };
        var result = model.Id == 0
            ? await _api.PostAsync("api/courses", body)
            : await _api.PutAsync($"api/courses/{model.Id}", body);
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Course saved." : result.Error;
        return RedirectToAction(nameof(Courses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleCourse(int id, bool isActive)
    {
        return await Toggle($"api/courses/{id}/status", isActive, nameof(Courses), "Course status updated.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignTeacher(int courseId, int teacherId)
    {
        var result = await _api.PutAsync($"api/courses/{courseId}/teacher", new { teacherId });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Teacher assigned." : result.Error;
        return RedirectToAction(nameof(Courses));
    }

    public async Task<IActionResult> Enrollments()
    {
        var result = await _api.GetAsync<List<EnrollmentRow>>("api/enrollments");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        return View(result.Data ?? new List<EnrollmentRow>());
    }

    public async Task<IActionResult> Certificates()
    {
        var result = await _api.GetAsync<List<CertificateRow>>("api/certificates");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        return View(result.Data ?? new List<CertificateRow>());
    }

    public async Task<IActionResult> CertificateFile(string code)
    {
        var file = await _api.DownloadAsync($"api/certificates/{Uri.EscapeDataString(code)}/pdf");
        var redirect = this.RedirectToLoginIfNeeded(file);
        if (redirect != null)
        {
            return redirect;
        }

        if (!file.Ok || file.Data == null)
        {
            TempData["Error"] = file.Error;
            return RedirectToAction(nameof(Certificates));
        }

        return File(file.Data, "application/pdf", file.FileName ?? "internship-letter.pdf");
    }

    private async Task<IActionResult> Toggle(string url, bool isActive, string action, string success)
    {
        var result = await _api.PutAsync(url, new { isActive });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? success : result.Error;
        return RedirectToAction(action);
    }
}
