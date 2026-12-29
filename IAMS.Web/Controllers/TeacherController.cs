using IAMS.Web.Filters;
using IAMS.Web.Models;
using IAMS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace IAMS.Web.Controllers;

[SessionAuthorize(Roles = "Teacher")]
public class TeacherController : Controller
{
    private readonly IamsApiClient _api;

    public TeacherController(IamsApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Dashboard()
    {
        var result = await _api.GetAsync<TeacherDashboard>("api/dashboard/teacher");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        if (!result.Ok)
        {
            TempData["Error"] = result.Error;
        }

        return View(result.Data ?? new TeacherDashboard());
    }

    public async Task<IActionResult> Courses()
    {
        var result = await _api.GetAsync<List<CourseRow>>("api/courses/mine");
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        return View(result.Data ?? new List<CourseRow>());
    }

    public async Task<IActionResult> Course(int id)
    {
        var course = await _api.GetAsync<CourseRow>($"api/courses/{id}");
        var redirect = this.RedirectToLoginIfNeeded(course);
        if (redirect != null)
        {
            return redirect;
        }

        var lectures = await _api.GetAsync<List<LectureRow>>($"api/courses/{id}/lectures");
        var assignments = await _api.GetAsync<List<AssignmentRow>>($"api/courses/{id}/assignments");
        var students = await _api.GetAsync<List<EnrollmentRow>>($"api/courses/{id}/students");

        if (!lectures.Ok)
        {
            TempData["Error"] = lectures.Error;
        }

        return View(new TeacherCoursePage
        {
            Course = course.Data,
            Lectures = lectures.Data ?? new List<LectureRow>(),
            Assignments = assignments.Data ?? new List<AssignmentRow>(),
            Students = students.Data ?? new List<EnrollmentRow>()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddLecture(int courseId, string title, string description, string? videoUrl, IFormFile? file)
    {
        var content = new MultipartFormDataContent();
        content.Add(new StringContent(title ?? ""), "Title");
        content.Add(new StringContent(description ?? ""), "Description");
        content.Add(new StringContent(videoUrl ?? ""), "VideoUrl");
        if (file != null)
        {
            content.Add(new StreamContent(file.OpenReadStream()), "File", file.FileName);
        }

        var result = await _api.PostFormAsync($"api/courses/{courseId}/lectures", content);
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Lecture added." : result.Error;
        return RedirectToAction(nameof(Course), new { id = courseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAssignment(int courseId, string title, string description, DateTime deadline)
    {
        var result = await _api.PostAsync($"api/courses/{courseId}/assignments", new { title, description, deadline });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok ? "Assignment created." : result.Error;
        return RedirectToAction(nameof(Course), new { id = courseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveResult(SaveResultViewModel model, int courseId)
    {
        var result = await _api.PostAsync($"api/results/enrollments/{model.EnrollmentId}", new
        {
            model.Marks,
            model.Grade,
            model.Remarks,
            model.Publish
        });
        var redirect = this.RedirectToLoginIfNeeded(result);
        if (redirect != null)
        {
            return redirect;
        }

        TempData[result.Ok ? "Success" : "Error"] = result.Ok
            ? (model.Publish ? "Result published." : "Result saved.")
            : result.Error;
        return RedirectToAction(nameof(Course), new { id = courseId });
    }

    public async Task<IActionResult> LectureFile(int id, int courseId)
    {
        return await Download($"api/lectures/{id}/file", courseId);
    }

    public async Task<IActionResult> AssignmentFile(int id, int courseId)
    {
        return await Download($"api/assignments/submissions/{id}/file", courseId);
    }

    private async Task<IActionResult> Download(string url, int courseId)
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
            return RedirectToAction(nameof(Course), new { id = courseId });
        }

        return File(file.Data, "application/octet-stream", file.FileName ?? "download");
    }
}
