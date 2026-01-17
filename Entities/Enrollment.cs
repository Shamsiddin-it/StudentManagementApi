using System;

namespace WebApi.Entities;

public class Enrollment: BaseEntity
{
    public int StudentId {get; set;}
    public int SubjectId {get; set;}
    public DateTime EnrolledAt {get; set;}=DateTime.UtcNow;
    public bool IsActive {get; set;}
}
