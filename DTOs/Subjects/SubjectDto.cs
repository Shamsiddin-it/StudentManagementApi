using System;

namespace WebApi.DTOs.Subjects;

public class SubjectDto
{
    public int Id {get; set;}
    public DateTime CreatedAt {get; set;}=DateTime.UtcNow;
}
