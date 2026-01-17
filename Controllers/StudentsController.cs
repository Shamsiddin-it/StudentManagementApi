using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs.Students;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController(IStudentService studentService) : ControllerBase
    {
        private readonly IStudentService _studentService = studentService;
        [HttpPost]
        public async Task<Response<string>> Add(AddStudentDto addStudentDto)
        {
            return await _studentService.Add(addStudentDto);
        }

        [HttpGet]
        public async Task<Response<List<StudentDto>>> Get()
        {
            return await _studentService.Get();
        }

        [HttpGet("{studentId}")]
        public async Task<Response<StudentDto>> GetById(int studentId)
        {
            return await _studentService.GetById(studentId);
        }

        [HttpPut("{studentId}")]
        public async Task<Response<string>> Update(int studentId, UpdateStudentDto updateStudentDto)
        {
            return await _studentService.Update(studentId, updateStudentDto);
        }

        [HttpPatch("{studentId}/deactivate")]
        public async Task<Response<string>> Deactivate(int studentId)
        {
            return await _studentService.Deactivate(studentId);
        }

        [HttpPatch("{studentId}/change-group")]
        public async Task<Response<string>> ChangeGroup(int studentId, int groupId)
        {
            return await _studentService.ChangeGroup(studentId, groupId);
        }
    }
}
