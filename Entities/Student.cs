using System;

namespace WebApi.Entities;

public class Student: BaseEntity
{
    public string FullName {get; set;}=null!;
    public DateTime? BirthDate {get; set;}
    public string? Phone {get; set;}
    public string? Email {get; set;}
    public bool IsActive {get; set;}=true;
    public int GroupId {get; set;}
}
