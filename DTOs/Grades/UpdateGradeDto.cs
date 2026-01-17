using System;
using WebApi.Enums;

namespace WebApi.DTOs.Grades;

public class UpdateGradeDto
{
    public int StudentId {get; set;}
    public int SubjectId {get; set;}
    public int TeacherId {get; set;}
    public int GradeValue {get; set;}
    public GradeType GradeType {get; set;}
    public string? Comment {get; set;}
}
