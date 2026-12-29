using IAMS.Api.Common;
using IAMS.Api.DTOs;
using IAMS.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IAMS.Api.Controllers;

[ApiController]
[Route("api/courses")]
[Authorize]
public class CoursesController : ControllerBase
{
    private readonly IAcademyService _academy;

    public CoursesController(IAcademyService academy)
    {
        _academy = academy;
    }

    [HttpGet()]
    public async Task<IActionResult> GetAll()
    {
        var activeOnly = User.IsInRole("Student");
        return Ok(await _academy.GetCoursesAsync(activeOnly));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        return Ok(await _academy.GetCourseAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(SaveCourseDto dto)
    {
        return Ok(await _academy.CreateCourseAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveCourseDto dto)
    {
        return Ok(await _academy.UpdateCourseAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> SetStatus(int id, ActiveDto dto)
    {
        await _academy.SetCourseActiveAsync(id, dto.IsActive);
        return Ok(new { message = "Course status updated." });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}/teacher")]
    public async Task<IActionResult> AssignTeacher(int id, AssignTeacherDto dto)
    {
        return Ok(await _academy.AssignTeacherAsync(id, dto.TeacherId));
    }

    [Authorize(Roles = "Teacher")]
    [HttpGet("mine")]
    public async Task<IActionResult> Mine()
    {
        return Ok(await _academy.GetTeacherCoursesAsync(UserClaims.TeacherId(User)));
    }

    [HttpGet("{id:int}/lectures")]
    public async Task<IActionResult> Lectures(int id)
    {
        var caller = Caller.From(User);
        return Ok(await _academy.GetLecturesAsync(id, caller.StudentId, caller.TeacherId, caller.IsAdmin));
    }

    [Authorize(Roles = "Teacher")]
    [HttpPost("{id:int}/lectures")]
    public async Task<IActionResult> AddLecture(int id, [FromForm] CreateLectureForm form)
    {
        return Ok(await _academy.AddLectureAsync(id, UserClaims.TeacherId(User), form));
    }

    [HttpGet("{id:int}/assignments")]
    public async Task<IActionResult> Assignments(int id)
    {
        var caller = Caller.From(User);
        return Ok(await _academy.GetAssignmentsAsync(id, caller.StudentId, caller.TeacherId, caller.IsAdmin));
    }

    [Authorize(Roles = "Teacher")]
    [HttpPost("{id:int}/assignments")]
    public async Task<IActionResult> AddAssignment(int id, CreateAssignmentDto dto)
    {
        return Ok(await _academy.AddAssignmentAsync(id, UserClaims.TeacherId(User), dto));
    }

    [HttpGet("{id:int}/students")]
    public async Task<IActionResult> Students(int id)
    {
        var caller = Caller.From(User);
        return Ok(await _academy.GetCourseEnrollmentsAsync(id, caller.TeacherId, caller.IsAdmin));
    }
}

[ApiController]
[Route("api/enrollments")]
[Authorize]
public class EnrollmentsController : ControllerBase
{
    private readonly IAcademyService _academy;

    public EnrollmentsController(IAcademyService academy)
    {
        _academy = academy;
    }

    [Authorize(Roles = "Student")]
    [HttpPost]
    public async Task<IActionResult> Enroll(EnrollDto dto)
    {
        return Ok(await _academy.EnrollAsync(UserClaims.StudentId(User), dto.CourseId));
    }

    [Authorize(Roles = "Student")]
    [HttpPost("drop")]
    public async Task<IActionResult> Drop()
    {
        await _academy.DropAsync(UserClaims.StudentId(User));
        return Ok(new { message = "Course dropped." });
    }

    [Authorize(Roles = "Student")]
    [HttpGet("mine")]
    public async Task<IActionResult> Mine()
    {
        return Ok(await _academy.GetMyEnrollmentsAsync(UserClaims.StudentId(User)));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _academy.GetAllEnrollmentsAsync());
    }
}

[ApiController]
[Route("api/lectures")]
[Authorize]
public class LecturesController : ControllerBase
{
    private readonly IAcademyService _academy;

    public LecturesController(IAcademyService academy)
    {
        _academy = academy;
    }

    [HttpGet("{id}/file")]
    public async Task<IActionResult> File(int id)
    {
        var caller = Caller.From(User);
        var file = await _academy.GetLectureFileAsync(id, caller.StudentId, caller.TeacherId, caller.IsAdmin);
        return File(file.Bytes, file.ContentType, file.FileName);
    }
}

[ApiController]
[Route("api/assignments")]
[Authorize]
public class AssignmentsController : ControllerBase
{
    private readonly IAcademyService _academy;

    public AssignmentsController(IAcademyService academy)
    {
        _academy = academy;
    }

    [Authorize(Roles = "Student")]
    [HttpPost("{id}/submissions")]
    public async Task<IActionResult> Submit(int id, [FromForm] SubmitAssignmentForm form)
    {
        await _academy.SubmitAssignmentAsync(UserClaims.StudentId(User), id, form);
        return Ok(new { message = "Assignment submitted." });
    }

    [HttpGet("submissions/{id}/file")]
    public async Task<IActionResult> File(int id)
    {
        var caller = Caller.From(User);
        var file = await _academy.GetAssignmentFileAsync(id, caller.StudentId, caller.TeacherId, caller.IsAdmin);
        return File(file.Bytes, file.ContentType, file.FileName);
    }
}

[ApiController]
[Route("api/results")]
[Authorize]
public class ResultsController : ControllerBase
{
    private readonly IAcademyService _academy;

    public ResultsController(IAcademyService academy)
    {
        _academy = academy;
    }

    [Authorize(Roles = "Teacher")]
    [HttpPost("enrollments/{enrollmentId}")]
    public async Task<IActionResult> Save(int enrollmentId, SaveResultDto dto)
    {
        return Ok(await _academy.SaveResultAsync(enrollmentId, UserClaims.TeacherId(User), dto));
    }

    [Authorize(Roles = "Student")]
    [HttpGet("mine")]
    public async Task<IActionResult> Mine()
    {
        return Ok(await _academy.GetMyResultsAsync(UserClaims.StudentId(User)));
    }
}

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboard;

    public DashboardController(IDashboardService dashboard)
    {
        _dashboard = dashboard;
    }

    [Authorize(Roles = "Student")]
    [HttpGet("student")]
    public async Task<IActionResult> Student()
    {
        return Ok(await _dashboard.GetStudentAsync(UserClaims.StudentId(User)));
    }

    [Authorize(Roles = "Teacher")]
    [HttpGet("teacher")]
    public async Task<IActionResult> Teacher()
    {
        return Ok(await _dashboard.GetTeacherAsync(UserClaims.TeacherId(User)));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public async Task<IActionResult> Admin()
    {
        return Ok(await _dashboard.GetAdminAsync());
    }
}
