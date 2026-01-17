using System;

namespace WebApi.DTOs.Students;

public class UpdateStudentDto
    {
        public string FullName { get; set; } = null!;
        public DateTime? BirthDate { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; } = true;
        public int GroupId { get; set; }
    }
