namespace IAMS.Api.Models;


public enum UserRole
{
    Admin = 1,
    Student = 2,
    Teacher = 3
}

public enum ApplicationStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Completed = 4
}

public enum InternshipTaskStatus
{
    Assigned = 1,
    Submitted = 2,
    Accepted = 3,
    Rejected = 4
}

public enum SubmissionReviewStatus
{
    Pending = 1,
    Accepted = 2,
    Rejected = 3
}

public enum EnrollmentStatus
{
    Active = 1,
    Dropped = 2,
    Completed = 3
}
