using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs.Teachers;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeachersController(ITeacherService teacherService) : ControllerBase
    {
        private readonly ITeacherService _teacherService = teacherService;

        [HttpPost]
        public async Task<Response<string>> Add(AddTeacherDto addTeacherDto)
        {
            return await _teacherService.Add(addTeacherDto);
        }

        [HttpGet]
        public async Task<Response<List<TeacherDto>>> Get()
        {
            return await _teacherService.Get();
        }

        [HttpGet("{teacherId}")]
        public async Task<Response<TeacherDto>> GetById(int teacherId)
        {
            return await _teacherService.GetById(teacherId);
        }

        [HttpPut("{teacherId}")]
        public async Task<Response<string>> Update(int teacherId, UpdateTeacherDto updateTeacherDto)
        {
            return await _teacherService.Update(teacherId, updateTeacherDto);
        }

        [HttpPatch("{teacherId}/deactivate")]
        public async Task<Response<string>> Deactivate(int teacherId)
        {
            return await _teacherService.Deactivate(teacherId);
        }
    }
}
