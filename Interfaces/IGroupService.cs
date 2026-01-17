using System;
using WebApi.DTOs.Groups;
using WebApi.Responses;

namespace WebApi.Interfaces;

public interface IGroupService
{
    Task<Response<string>> Add(AddGroupDto addGroupDto);
    Task<Response<List<GroupDto>>> Get();
    Task<Response<GroupDto>> GetById(int groupId);
    Task<Response<string>> Update(int groupId, UpdateGroupDto updateGroupDto);
    Task<Response<string>> Deactivate(int groupId);
    Task<Response<GroupWithStudents>> GetWithStudents(int groupId);
}
