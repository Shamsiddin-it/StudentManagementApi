using System;
using WebApi.Enums;

namespace WebApi.Entities;

public class Grade: BaseEntity
{
    public int StudentId {get; set;}
    public int SubjectId {get; set;}
    public int TeacherId {get; set;}
    public int GradeValue {get; set;}
    public GradeType GradeType {get; set;}
    public string? Comment {get; set;}
}
