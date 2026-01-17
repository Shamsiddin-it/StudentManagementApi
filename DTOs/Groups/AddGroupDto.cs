using System;

namespace WebApi.DTOs.Groups;

public class AddGroupDto
{
    public string Name {get; set;}=null!;
    public DateTime? StartDate {get; set;}
    public DateTime? EndDate {get; set;}
    public bool IsActive {get; set;}=true;
    public int TeacherId {get; set;}
}
