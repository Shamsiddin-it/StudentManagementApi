using System;

namespace WebApi.DTOs.Groups;

public class UpdateGroupDto
{
    public string Name {get; set;}=null!;
    public DateTime? StartDate {get; set;}
    public DateTime? EndDate {get; set;}
    public int TeacherId {get; set;}
}
