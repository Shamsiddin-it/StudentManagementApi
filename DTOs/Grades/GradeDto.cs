using System;
using WebApi.Enums;

namespace WebApi.DTOs.Grades;

public class GradeDto
{
    public int Id {get; set;}
    public DateTime CreatedAt {get; set;}=DateTime.UtcNow;
    public int StudentId {get; set;}
    public int SubjectId {get; set;}
    public int TeacherId {get; set;}
    public int GradeValue {get; set;}
    public GradeType GradeType {get; set;}
    public string? Comment {get; set;}
}
