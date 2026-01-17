using System;

namespace WebApi.DTOs.Enrollments;

public class AddEnrollmentDto
{
    public int StudentId {get; set;}
    public int SubjectId {get; set;}
    public DateTime EnrolledAt {get; set;}=DateTime.UtcNow;
    public bool IsActive {get; set;}
}
