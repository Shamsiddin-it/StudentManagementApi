using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs.Students;
using WebApi.DTOs.Subjects;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectsController(ISubjectService subjectService) : ControllerBase
    {
        private readonly ISubjectService _subjectService = subjectService;
        
        [HttpPost]
        public async Task<Response<string>> Add(AddSubjectDto addSubjectDto)
        {
            return await _subjectService.Add(addSubjectDto);
        }

        [HttpGet]
        public async Task<Response<List<SubjectDto>>> Get()
        {
            return await _subjectService.Get();
        }

        [HttpGet("{subjectId}")]
        public async Task<Response<SubjectDto>> GetById(int subjectId)
        {
            return await _subjectService.GetById(subjectId);
        }

        [HttpPut("{subjectId}")]
        public async Task<Response<string>> Update(int subjectId, UpdateSubjectDto updateSubjectDto)
        {
            return await _subjectService.Update(subjectId, updateSubjectDto);
        }

        [HttpGet("{subjectId}/students")]
        public async Task<Response<StudentDto>> StudentsOfSubject(int subjectId)
        {
            return await _subjectService.StudentsOfSubject(subjectId);
        }
    }
}
