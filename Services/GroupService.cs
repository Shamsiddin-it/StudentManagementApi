using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Dapper;
using WebApi.Data;
using WebApi.DTOs.Groups;
using WebApi.DTOs.Students;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Services;

public class GroupService(ApplicationDbContext applicationDbContext) : IGroupService
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    public async Task<Response<string>> Add(AddGroupDto addGroupDto)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                insert into groups
                (
                    name,
                    startdate,
                    enddate,
                    isactive,
                    teacherid,
                    createdat
                )
                values
                (
                    @Name,
                    @StartDate,
                    @EndDate,
                    @IsActive,
                    @TeacherId,
                    @CreatedAt
                );
            ";

            var res = await conn.ExecuteAsync(query, new
            {
                addGroupDto.Name,
                addGroupDto.StartDate,
                addGroupDto.EndDate,
                addGroupDto.IsActive,
                addGroupDto.TeacherId,
                CreatedAt = DateTime.UtcNow
            });

            return res == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "Group was not added")
                : new Response<string>(HttpStatusCode.OK, "Group added successfully!");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                $"Error while adding group: {ex.Message}"
            );
        }
    }

    public async Task<Response<string>> Deactivate(int groupId)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                update groups
                set isactive = false
                where id = @GroupId;
            ";

            var res = await conn.ExecuteAsync(query, new { GroupId = groupId });

            return res == 0
                ? new Response<string>(HttpStatusCode.NotFound, "Group not found (not deactivated)")
                : new Response<string>(HttpStatusCode.OK, "Group deactivated successfully!");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                $"Error while deactivating group: {ex.Message}"
            );
        }
    }

    public async Task<Response<List<GroupDto>>> Get()
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                select
                    g.id as Id,
                    g.createdat as CreatedAt,
                    g.name as Name,
                    g.startdate::timestamp as StartDate,
                    g.enddate::timestamp as EndDate,
                    g.isactive as IsActive,
                    g.teacherid as TeacherId,
                    (
                        select count(*)
                        from students s
                        where s.groupid = g.id
                    ) as StudentsCount
                from groups g
                order by g.id;
            ";

            var res = await conn.QueryAsync<GroupDto>(query);

            return new Response<List<GroupDto>>(HttpStatusCode.OK, "Groups list", res.AsList());
        }
        catch (Exception ex)
        {
            return new Response<List<GroupDto>>(
                HttpStatusCode.InternalServerError,
                $"Error while getting groups: {ex.Message}"
            );
        }
    }

    public async Task<Response<GroupDto>> GetById(int groupId)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                select
                    g.id as Id,
                    g.createdat as CreatedAt,
                    g.name as Name,
                    g.startdate::timestamp as StartDate,
                    g.enddate::timestamp as EndDate,
                    g.isactive as IsActive,
                    g.teacherid as TeacherId,
                    (
                        select count(*)
                        from students s
                        where s.groupid = g.id
                    ) as StudentsCount
                from groups g
                where g.id = @GroupId;
            ";

            var res = await conn.QueryFirstOrDefaultAsync<GroupDto>(query, new { GroupId = groupId });

            return res is null
                ? new Response<GroupDto>(HttpStatusCode.NotFound, "Group not found")
                : new Response<GroupDto>(HttpStatusCode.OK, "Group found", res);
        }
        catch (Exception ex)
        {
            return new Response<GroupDto>(
                HttpStatusCode.InternalServerError,
                $"Error while getting group: {ex.Message}"
            );
        }
    }

    public async Task<Response<GroupWithStudents>> GetWithStudents(int groupId)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var groupQuery = @"
                select
                    g.id as Id,
                    g.createdat as CreatedAt,
                    g.name as Name,
                    g.startdate::timestamp as StartDate,
                    g.enddate::timestamp as EndDate,
                    g.isactive as IsActive,
                    g.teacherid as TeacherId
                from groups g
                where g.id = @GroupId;
            ";

            var studentsQuery = @"
                select
                    s.id as Id,
                    s.fullname as FullName,
                    s.birthdate as BirthDate,
                    s.phone as Phone,
                    s.email as Email,
                    s.isactive as IsActive,
                    s.groupid as GroupId
                from students s
                where s.groupid = @GroupId
                order by s.id;
            ";

            var group = await conn.QueryFirstOrDefaultAsync<GroupWithStudents>(
                groupQuery,
                new { GroupId = groupId }
            );

            if (group is null)
                return new Response<GroupWithStudents>(HttpStatusCode.NotFound, "Group not found");

            var students = await conn.QueryAsync<StudentDto>(studentsQuery, new { GroupId = groupId });

            group.studentsOfGroup = students.AsList();
            group.StudentsCount = group.studentsOfGroup.Count;

            return new Response<GroupWithStudents>(HttpStatusCode.OK, "Group with students", group);
        }
        catch (Exception ex)
        {
            return new Response<GroupWithStudents>(
                HttpStatusCode.InternalServerError,
                $"Error while getting group with students: {ex.Message}"
            );
        }
    }

    public async Task<Response<string>> Update(int groupId, UpdateGroupDto updateGroupDto)
    {
        try
        {
            using var conn = _dbContext.Connection();

            var query = @"
                update groups
                set
                    name = @Name,
                    startdate = @StartDate,
                    enddate = @EndDate,
                    teacherid = @TeacherId
                where id = @GroupId;
            ";

            var res = await conn.ExecuteAsync(query, new
            {
                GroupId = groupId,
                updateGroupDto.Name,
                updateGroupDto.StartDate,
                updateGroupDto.EndDate,
                updateGroupDto.TeacherId
            });

            return res == 0
                ? new Response<string>(HttpStatusCode.NotFound, "Group not found (not updated)")
                : new Response<string>(HttpStatusCode.OK, "Group updated successfully!");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                $"Error while updating group: {ex.Message}"
            );
        }
    }
}
