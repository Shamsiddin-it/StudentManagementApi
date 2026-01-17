using System;
using WebApi.DTOs.Students;
using WebApi.DTOs.Subjects;
using WebApi.Responses;

namespace WebApi.Interfaces;

public interface ISubjectService
{
    Task<Response<string>> Add(AddSubjectDto addSubjectDto);
    Task<Response<List<SubjectDto>>> Get();
    Task<Response<SubjectDto>> GetById(int subjectId);
    Task<Response<string>> Update(int subjectId, UpdateSubjectDto updateSubjectDto);
    Task<Response<StudentDto>> StudentsOfSubject(int subjectId);
}
