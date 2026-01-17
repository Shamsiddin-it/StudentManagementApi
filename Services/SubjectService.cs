using System;
using WebApi.Data;
using WebApi.DTOs.Students;
using WebApi.DTOs.Subjects;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Services;

public class SubjectService(ApplicationDbContext applicationDbContext): ISubjectService
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    public Task<Response<string>> Add(AddSubjectDto addSubjectDto)
    {
        throw new NotImplementedException();
    }

    public Task<Response<List<SubjectDto>>> Get()
    {
        throw new NotImplementedException();
    }

    public Task<Response<SubjectDto>> GetById(int subjectId)
    {
        throw new NotImplementedException();
    }

    public Task<Response<StudentDto>> StudentsOfSubject(int subjectId)
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> Update(int subjectId, UpdateSubjectDto updateSubjectDto)
    {
        throw new NotImplementedException();
    }
}
