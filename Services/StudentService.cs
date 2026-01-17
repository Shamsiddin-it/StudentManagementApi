using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Dapper;
using WebApi.Data;
using WebApi.DTOs.Students;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Services;

public class StudentService(ApplicationDbContext applicationDbContext) : IStudentService
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    public async Task<Response<string>> Add(AddStudentDto addStudentDto)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                insert into students
                (
                    fullname,
                    birthdate,
                    phone,
                    email,
                    isactive,
                    groupid
                )
                values
                (
                    @FullName,
                    @BirthDate,
                    @Phone,
                    @Email,
                    @IsActive,
                    @GroupId
                );
            ";

            var result = await conn.ExecuteAsync(query, addStudentDto);

            return result > 0
                ? new Response<string>(HttpStatusCode.OK, "Student added successfully")
                : new Response<string>(HttpStatusCode.InternalServerError, "Student was not added");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                $"Error while adding student: {ex.Message}"
            );
        }
    }

    public async Task<Response<string>> ChangeGroup(int studentId, int groupId)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                update students
                set groupid = @GroupId
                where id = @StudentId;
            ";

            var res = await conn.ExecuteAsync(query, new { StudentId = studentId, GroupId = groupId });

            return res == 0
                ? new Response<string>(HttpStatusCode.NotFound, "Student not found (group not changed)")
                : new Response<string>(HttpStatusCode.OK, "Changed student's group successfully!");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                $"Error while changing group: {ex.Message}"
            );
        }
    }

    public async Task<Response<string>> Deactivate(int studentId)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                update students
                set isactive = false
                where id = @StudentId;
            ";

            var res = await conn.ExecuteAsync(query, new { StudentId = studentId });

            return res == 0
                ? new Response<string>(HttpStatusCode.NotFound, "Student not found (not deactivated)")
                : new Response<string>(HttpStatusCode.OK, "Student deactivated successfully");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                $"Error while deactivating student: {ex.Message}"
            );
        }
    }

    public async Task<Response<List<StudentDto>>> Get()
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                select
                    id as Id,
                    fullname as FullName,
                    birthdate as BirthDate,
                    phone as Phone,
                    email as Email,
                    isactive as IsActive,
                    groupid as GroupId
                from students
                order by id;
            ";

            var res = await conn.QueryAsync<StudentDto>(query);

            return new Response<List<StudentDto>>(HttpStatusCode.OK, "Students list", res.AsList());
        }
        catch (Exception ex)
        {
            return new Response<List<StudentDto>>(
                HttpStatusCode.InternalServerError,
                $"Error while getting students: {ex.Message}"
            );
        }
    }

    public async Task<Response<StudentDto>> GetById(int studentId)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                select
                    id as Id,
                    fullname as FullName,
                    birthdate as BirthDate,
                    phone as Phone,
                    email as Email,
                    isactive as IsActive,
                    groupid as GroupId
                from students
                where id = @StudentId;
            ";

            var res = await conn.QueryFirstOrDefaultAsync<StudentDto>(query, new { StudentId = studentId });

            return res is null
                ? new Response<StudentDto>(HttpStatusCode.NotFound, "Student not found")
                : new Response<StudentDto>(HttpStatusCode.OK, "Student found", res);
        }
        catch (Exception ex)
        {
            return new Response<StudentDto>(
                HttpStatusCode.InternalServerError,
                $"Error while getting student: {ex.Message}"
            );
        }
    }

    public async Task<Response<string>> Update(int studentId, UpdateStudentDto updateStudentDto)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                update students
                set
                    fullname  = @FullName,
                    birthdate = @BirthDate,
                    phone     = @Phone,
                    email     = @Email,
                    isactive  = @IsActive,
                    groupid   = @GroupId
                where id = @StudentId;
            ";

            var res = await conn.ExecuteAsync(query, new
            {
                StudentId = studentId,
                updateStudentDto.FullName,
                updateStudentDto.BirthDate,
                updateStudentDto.Phone,
                updateStudentDto.Email,
                updateStudentDto.IsActive,
                updateStudentDto.GroupId
            });

            return res == 0
                ? new Response<string>(HttpStatusCode.NotFound, "Student not found (not updated)")
                : new Response<string>(HttpStatusCode.OK, "Student updated successfully");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                $"Error while updating student: {ex.Message}"
            );
        }
    }

}
