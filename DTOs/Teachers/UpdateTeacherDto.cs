using System;

namespace WebApi.DTOs.Teachers;

public class UpdateTeacherDto
{
    public string FullName {get; set;}=null!;
    public string? Email {get; set;}
    public string? Phone {get; set;}
    public bool IsActive {get; set;}=true;
    public DateTime? HiredAt {get; set;}
}
