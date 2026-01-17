using System;

namespace WebApi.DTOs.Enrollments;

public class UpdateEnrollmentDto
{
    public int StudentId {get; set;}
    public int SubjectId {get; set;}
    public DateTime EnrolledAt {get; set;}=DateTime.UtcNow;
    public bool IsActive {get; set;}
}
