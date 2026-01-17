using System;

namespace WebApi.Entities;

public class Subject: BaseEntity
{
    public string Name {get; set;}=null!;
    public string? Description {get; set;}
    public int Hours {get; set;}
}
