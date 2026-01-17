using System;

namespace WebApi.DTOs.Enrollments;

public class EnrollmentDto
{
    public int Id {get; set;}
    public int StudentId {get; set;}
    public int SubjectId {get; set;}
    public DateTime EnrolledAt {get; set;}=DateTime.UtcNow;
    public bool IsActive {get; set;}
    public DateTime CreatedAt {get; set;}=DateTime.UtcNow;
}
