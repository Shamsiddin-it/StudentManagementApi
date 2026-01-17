using System;
using WebApi.DTOs.Students;
using WebApi.Responses;

namespace WebApi.Interfaces;

public interface IStudentService
{
    Task<Response<string>> Add(AddStudentDto addStudentDto);
    Task<Response<List<StudentDto>>> Get();
    Task<Response<StudentDto>> GetById(int studentId);
    Task<Response<string>> Update(int studentId, UpdateStudentDto updateStudentDto);
    Task<Response<string>> Deactivate(int studentId);
    Task<Response<string>> ChangeGroup(int studentId, int groupId); 
}
