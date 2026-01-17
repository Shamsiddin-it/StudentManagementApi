using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Dapper;
using WebApi.Data;
using WebApi.DTOs.Teachers;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Services;

public class TeacherService(ApplicationDbContext applicationDbContext) : ITeacherService
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    public async Task<Response<string>> Add(AddTeacherDto addTeacherDto)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                insert into teachers
                (
                    fullname,
                    email,
                    phone,
                    isactive,
                    hiredat
                )
                values
                (
                    @FullName,
                    @Email,
                    @Phone,
                    @IsActive,
                    @HiredAt
                );
            ";

            var res = await conn.ExecuteAsync(query, new
            {
                addTeacherDto.FullName,
                addTeacherDto.Email,
                addTeacherDto.Phone,
                addTeacherDto.IsActive,
                addTeacherDto.HiredAt,
            });

            return res == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "Teacher was not added")
                : new Response<string>(HttpStatusCode.OK, "Teacher added successfully");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                $"Error while adding teacher: {ex.Message}"
            );
        }
    }

    public async Task<Response<List<TeacherDto>>> Get()
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                select
                    id as Id,
                    fullname as FullName,
                    email as Email,
                    phone as Phone,
                    isactive as IsActive,
                    hiredat::timestamp as HiredAt,
                    createdat as CreatedAt
                from teachers
                order by id;
            ";

            var res = await conn.QueryAsync<TeacherDto>(query);

            return new Response<List<TeacherDto>>(HttpStatusCode.OK, "Teachers list", res.AsList());
        }
        catch (Exception ex)
        {
            return new Response<List<TeacherDto>>(
                HttpStatusCode.InternalServerError,
                $"Error while getting teachers: {ex.Message}"
            );
        }
    }

    public async Task<Response<TeacherDto>> GetById(int teacherId)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                select
                    id as Id,
                    fullname as FullName,
                    email as Email,
                    phone as Phone,
                    isactive as IsActive,
                    hiredat::timestamp as HiredAt,
                    createdat as CreatedAt
                from teachers
                where id = @TeacherId;
            ";

            var teacher = await conn.QueryFirstOrDefaultAsync<TeacherDto>(
                query,
                new { TeacherId = teacherId }
            );

            return teacher is null
                ? new Response<TeacherDto>(HttpStatusCode.NotFound, "Teacher not found")
                : new Response<TeacherDto>(HttpStatusCode.OK, "Teacher found", teacher);
        }
        catch (Exception ex)
        {
            return new Response<TeacherDto>(
                HttpStatusCode.InternalServerError,
                $"Error while getting teacher: {ex.Message}"
            );
        }
    }

    public async Task<Response<string>> Update(int teacherId, UpdateTeacherDto updateTeacherDto)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                update teachers
                set
                    fullname = @FullName,
                    email = @Email,
                    phone = @Phone,
                    isactive = @IsActive,
                    hiredat = @HiredAt
                where id = @TeacherId;
            ";

            var res = await conn.ExecuteAsync(query, new
            {
                TeacherId = teacherId,
                updateTeacherDto.FullName,
                updateTeacherDto.Email,
                updateTeacherDto.Phone,
                updateTeacherDto.IsActive,
                updateTeacherDto.HiredAt
            });

            return res == 0
                ? new Response<string>(HttpStatusCode.NotFound, "Teacher not found (not updated)")
                : new Response<string>(HttpStatusCode.OK, "Teacher updated successfully");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                $"Error while updating teacher: {ex.Message}"
            );
        }
    }

    public async Task<Response<string>> Deactivate(int teacherId)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                update teachers
                set isactive = false
                where id = @TeacherId;
            ";

            var res = await conn.ExecuteAsync(query, new { TeacherId = teacherId });

            return res == 0
                ? new Response<string>(HttpStatusCode.NotFound, "Teacher not found (not deactivated)")
                : new Response<string>(HttpStatusCode.OK, "Teacher deactivated successfully");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                $"Error while deactivating teacher: {ex.Message}"
            );
        }
    }
}
