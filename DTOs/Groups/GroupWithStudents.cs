using System;
using WebApi.DTOs.Students;

namespace WebApi.DTOs.Groups;

public class GroupWithStudents
{
    public int Id {get; set;}
    public DateTime CreatedAt {get; set;}=DateTime.UtcNow;
    public string Name {get; set;}=null!;
    public DateTime? StartDate {get; set;}
    public DateTime? EndDate {get; set;}
    public bool IsActive {get; set;}=true;
    public int TeacherId {get; set;}
    public int StudentsCount {get; set;}
    public List<StudentDto> studentsOfGroup {get; set;}=[];
}
