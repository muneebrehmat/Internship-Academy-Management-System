using IAMS.Api.Common;
using IAMS.Api.DTOs;
using IAMS.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IAMS.Api.Controllers;

[ApiController]
[Route("api/internship-fields")]
[Authorize]
public class InternshipFieldsController : ControllerBase
{
    private readonly IInternshipService _internships;

    public InternshipFieldsController(IInternshipService internships)
    {
        _internships = internships;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var activeOnly = !User.IsInRole("Admin");
        return Ok(await _internships.GetFieldsAsync(activeOnly));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(SaveFieldDto dto)
    {
        return Ok(await _internships.CreateFieldAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SaveFieldDto dto)
    {
        return Ok(await _internships.UpdateFieldAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/status")]
    public async Task<IActionResult> SetStatus(int id, ActiveDto dto)
    {
        await _internships.SetFieldActiveAsync(id, dto.IsActive);
        return Ok(new { message = "Field status updated." });
    }
}

[ApiController]
[Route("api/internship-applications")]
[Authorize]
public class InternshipApplicationsController : ControllerBase
{
    private readonly IInternshipService _internships;

    public InternshipApplicationsController(IInternshipService internships)
    {
        _internships = internships;
    }

    [Authorize(Roles = "Student")]
    [HttpPost]
    public async Task<IActionResult> Apply(ApplyDto dto)
    {
        return Ok(await _internships.ApplyAsync(UserClaims.StudentId(User), dto.InternshipFieldId));
    }

    [Authorize(Roles = "Student")]
    [HttpGet("mine")]
    public async Task<IActionResult> Mine()
    {
        return Ok(await _internships.GetMyApplicationsAsync(UserClaims.StudentId(User)));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _internships.GetAllApplicationsAsync());
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/approve")]
    public async Task<IActionResult> Approve(int id, ApproveDto? dto)
    {
        return Ok(await _internships.ApproveAsync(id, dto?.Remarks));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/reject")]
    public async Task<IActionResult> Reject(int id, RejectDto dto)
    {
        return Ok(await _internships.RejectAsync(id, dto.Remarks));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/tasks")]
    public async Task<IActionResult> AssignTasks(int id, AssignTasksDto dto)
    {
        return Ok(await _internships.AssignTasksAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{id}/tasks")]
    public async Task<IActionResult> Tasks(int id)
    {
        return Ok(await _internships.GetTasksForApplicationAsync(id));
    }
}

[ApiController]
[Route("api/internship-tasks")]
[Authorize]
public class InternshipTasksController : ControllerBase
{
    private readonly IInternshipService _internships;

    public InternshipTasksController(IInternshipService internships)
    {
        _internships = internships;
    }

    [Authorize(Roles = "Student")]
    [HttpGet("mine")]
    public async Task<IActionResult> Mine()
    {
        return Ok(await _internships.GetMyTasksAsync(UserClaims.StudentId(User)));
    }

    [Authorize(Roles = "Student")]
    [HttpPost("{id}/submissions")]
    public async Task<IActionResult> Submit(int id, [FromForm] SubmitTaskForm form)
    {
        return Ok(await _internships.SubmitTaskAsync(UserClaims.StudentId(User), id, form));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/review")]
    public async Task<IActionResult> Review(int id, ReviewDto dto)
    {
        return Ok(await _internships.ReviewTaskAsync(id, dto));
    }

    [Authorize(Roles = "Admin,Student")]
    [HttpGet("{id}/file")]
    public async Task<IActionResult> File(int id)
    {
        var caller = Caller.From(User);
        var file = await _internships.GetTaskFileAsync(id, caller.StudentId, caller.IsAdmin);
        return File(file.Bytes, file.ContentType, file.FileName);
    }
}

[ApiController]
[Route("api/certificates")]
public class CertificatesController : ControllerBase
{
    private readonly IInternshipService _internships;

    public CertificatesController(IInternshipService internships)
    {
        _internships = internships;
    }

    [AllowAnonymous]
    [HttpGet("verify/{code}")]
    public async Task<IActionResult> Verify(string code)
    {
        return Ok(await _internships.VerifyAsync(code));
    }

    [Authorize(Roles = "Student")]
    [HttpGet("mine")]
    public async Task<IActionResult> Mine()
    {
        var certificate = await _internships.GetMyCertificateAsync(UserClaims.StudentId(User));
        if (certificate == null)
        {
            return NotFound(new { message = "Your internship letter is not ready yet." });
        }

        return Ok(certificate);
    }

    [Authorize(Roles = "Student")]
    [HttpGet("mine/pdf")]
    public async Task<IActionResult> DownloadMine()
    {
        var file = await _internships.GetMyCertificatePdfAsync(UserClaims.StudentId(User));
        return File(file.Bytes, file.ContentType, file.FileName);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _internships.GetAllCertificatesAsync());
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{code}/pdf")]
    public async Task<IActionResult> Download(string code)
    {
        var file = await _internships.GetCertificatePdfByCodeAsync(code);
        return File(file.Bytes, file.ContentType, file.FileName);
    }
}
