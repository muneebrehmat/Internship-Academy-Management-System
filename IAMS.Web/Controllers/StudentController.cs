using IAMS.Web.Filters;
using IAMS.Web.Models;
using IAMS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace IAMS.Web.Controllers;

[SessionAuthorize(Roles = "Student")]
public class StudentController : Controller
{
    private readonly IamsApiClient _api;

    public StudentController(IamsApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Dashboard()
    {
        var result = await _api.GetAsync<StudentDashboard>("api/dashboard/student");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        if (!result.Ok)
        {
            TempData["Error"] = result.Error;
        }

        return View(result.Data ?? new StudentDashboard());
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
    public async Task<IActionResult> Apply(int internshipFieldId)
    {
        var result = await _api.PostAsync("api/internship-applications", new { internshipFieldId });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Application submitted." : result.Error;
        return RedirectToAction(nameof(Applications));
    }

    public async Task<IActionResult> Applications()
    {
        var result = await _api.GetAsync<List<ApplicationRow>>("api/internship-applications/mine");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        return View(result.Data ?? new List<ApplicationRow>());
    }

    public async Task<IActionResult> Tasks()
    {
        var result = await _api.GetAsync<List<TaskRow>>("api/internship-tasks/mine");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        return View(result.Data ?? new List<TaskRow>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitTask(int id, string notes, IFormFile? file)
    {
        var content = new MultipartFormDataContent();
        content.Add(new StringContent(notes ?? ""), "Notes");
        if (file != null)
        {
            var stream = new StreamContent(file.OpenReadStream());
            content.Add(stream, "File", file.FileName);
        }

        var result = await _api.PostFormAsync($"api/internship-tasks/{id}/submissions", content);
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Task submitted." : result.Error;
        return RedirectToAction(nameof(Tasks));
    }

    public async Task<IActionResult> TaskFile(int id)
    {
        var file = await _api.DownloadAsync($"api/internship-tasks/{id}/file");
        var redirect = this.RedirectToLoginIfNeeded(file);
        if (redirect != null)
        {
            return redirect;
        }

        if (!file.Ok || file.Data == null)
        {
            TempData["Error"] = file.Error;
            return RedirectToAction(nameof(Tasks));
        }

        return File(file.Data, "application/octet-stream", file.FileName ?? "submission");
    }

    public async Task<IActionResult> Certificate()
    {
        var file = await _api.DownloadAsync("api/certificates/mine/pdf");
        var redirect = this.RedirectToLoginIfNeeded(file);
        if (redirect != null)
        {
            return redirect;
        }

        if (!file.Ok || file.Data == null)
        {
            TempData["Error"] = file.Error;
            return RedirectToAction(nameof(Applications));
        }

        return File(file.Data, "application/pdf", file.FileName ?? "internship-letter.pdf");
    }

    public async Task<IActionResult> Courses()
    {
        var courses = await _api.GetAsync<List<CourseRow>>("api/courses");
        var redirect = this.RedirectToLoginIfNeeded(courses);
        if (redirect != null)
        {
            return redirect;
        }

        var enrollments = await _api.GetAsync<List<EnrollmentRow>>("api/enrollments/mine");
        redirect = this.RedirectToLoginIfNeeded(enrollments);
        if (redirect != null)
        {
            return redirect;
        }

        var history = enrollments.Data ?? new List<EnrollmentRow>();
        return View(new StudentCoursesPage
        {
            Courses = courses.Data ?? new List<CourseRow>(),
            Enrollments = history,
            ActiveEnrollment = history.FirstOrDefault(item => item.Status == "Active")
        });
    }

    public async Task<IActionResult> Course(int id)
    {
        var enrollments = await _api.GetAsync<List<EnrollmentRow>>("api/enrollments/mine");
        var redirect = this.RedirectToLoginIfNeeded(enrollments);
        if (redirect != null)
        {
            return redirect;
        }

        var enrollment = enrollments.Data?.FirstOrDefault(item => item.CourseId == id && item.Status != "Dropped");
        if (enrollment == null)
        {
            TempData["Error"] = "Enroll in this course before opening it.";
            return RedirectToAction(nameof(Courses));
        }

        var course = await _api.GetAsync<CourseRow>($"api/courses/{id}");
        var lectures = await _api.GetAsync<List<LectureRow>>($"api/courses/{id}/lectures");
        var assignments = await _api.GetAsync<List<AssignmentRow>>($"api/courses/{id}/assignments");

        return View(new StudentCoursePage
        {
            Course = course.Data,
            Enrollment = enrollment,
            Lectures = lectures.Data ?? new List<LectureRow>(),
            Assignments = assignments.Data ?? new List<AssignmentRow>()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(int courseId)
    {
        var result = await _api.PostAsync("api/enrollments", new { courseId });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "You are enrolled." : result.Error;
        return RedirectToAction(nameof(Courses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Drop()
    {
        var result = await _api.PostAsync("api/enrollments/drop", new { });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Course dropped. You can enroll in another course." : result.Error;
        return RedirectToAction(nameof(Courses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitAssignment(int id, int courseId, string answerText, IFormFile? file)
    {
        var content = new MultipartFormDataContent();
        content.Add(new StringContent(answerText ?? ""), "AnswerText");
        if (file != null)
        {
            content.Add(new StreamContent(file.OpenReadStream()), "File", file.FileName);
        }

        var result = await _api.PostFormAsync($"api/assignments/{id}/submissions", content);
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Assignment submitted." : result.Error;
        return RedirectToAction(nameof(Course), new { id = courseId });
    }

    public async Task<IActionResult> LectureFile(int id, int courseId)
    {
        return await Download($"api/lectures/{id}/file", nameof(Course), courseId);
    }

    public async Task<IActionResult> AssignmentFile(int id, int courseId)
    {
        return await Download($"api/assignments/submissions/{id}/file", nameof(Course), courseId);
    }

    public async Task<IActionResult> Results()
    {
        var result = await _api.GetAsync<List<ResultRow>>("api/results/mine");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        return View(result.Data ?? new List<ResultRow>());
    }

    private async Task<IActionResult> Download(string url, string action, int courseId)
    {
        var file = await _api.DownloadAsync(url);
        var redirect = this.RedirectToLoginIfNeeded(file);
        if (redirect != null)
        {
            return redirect;
        }

        if (!file.Ok || file.Data == null)
        {
            TempData["Error"] = file.Error;
            return RedirectToAction(action, new { id = courseId });
        }

        return File(file.Data, "application/octet-stream", file.FileName ?? "download");
    }
}
