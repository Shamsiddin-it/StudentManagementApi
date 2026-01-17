using System;

namespace WebApi.Entities;

public class Teacher: BaseEntity
{
    public string FullName {get; set;}=null!;
    public string? Email {get; set;}
    public string? Phone {get; set;}
    public bool IsActive {get; set;}=true;
    public DateTime? HiredAt {get; set;}
}
