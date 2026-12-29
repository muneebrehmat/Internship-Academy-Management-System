namespace IAMS.Api.DTOs;

public class StudentListDto
{
    public int StudentId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
}

public class TeacherListDto
{
    public int TeacherId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class FileDownloadDto
{
    public byte[] Bytes { get; set; } = [];
    public string FileName { get; set; } = "file";
    public string ContentType { get; set; } = "application/octet-stream";
}
