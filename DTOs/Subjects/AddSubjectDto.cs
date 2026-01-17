using System;

namespace WebApi.DTOs.Subjects;

public class AddSubjectDto
{
    public string Name {get; set;}=null!;
    public string? Description {get; set;}
    public int Hours {get; set;}
}
