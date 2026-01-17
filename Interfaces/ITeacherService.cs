using System;
using WebApi.DTOs.Teachers;
using WebApi.Responses;

namespace WebApi.Interfaces;

public interface ITeacherService
{
    Task<Response<string>> Add(AddTeacherDto addTeacherDto);
    Task<Response<List<TeacherDto>>> Get();
    Task<Response<TeacherDto>> GetById(int teacherId);
    Task<Response<string>> Update(int teacherId, UpdateTeacherDto updateTeacherDto);
    Task<Response<string>> Deactivate(int teacherId);
}
