using IAMS.Api.Common;
using IAMS.Api.DTOs;
using IAMS.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IAMS.Api.Controllers;

[ApiController]
[Route("api/students")]
[Authorize(Roles = "Admin")]
public class StudentsController : ControllerBase
{
    private readonly IAdminUserService _admin;

    public StudentsController(IAdminUserService admin)
    {
        _admin = admin;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _admin.GetStudentsAsync());
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> SetStatus(int id, ActiveDto dto)
    {
        await _admin.SetStudentActiveAsync(id, dto.IsActive, UserClaims.UserId(User));
        return Ok(new { message = "Student status updated." });
    }
}

[ApiController]
[Route("api/teachers")]
[Authorize(Roles = "Admin")]
public class TeachersController : ControllerBase
{
    private readonly IAdminUserService _admin;

    public TeachersController(IAdminUserService admin)
    {
        _admin = admin;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _admin.GetTeachersAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTeacherDto dto)
    {
        await _admin.CreateTeacherAsync(dto);
        return Ok(new { message = "Teacher account created." });
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> SetStatus(int id, ActiveDto dto)
    {
        await _admin.SetTeacherActiveAsync(id, dto.IsActive, UserClaims.UserId(User));
        return Ok(new { message = "Teacher status updated." });
    }
}
