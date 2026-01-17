using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs.Groups;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupsController(IGroupService groupService) : ControllerBase
    {
        private readonly IGroupService _groupService = groupService;

        [HttpPost]
        public async Task<Response<string>> Add(AddGroupDto addGroupDto)
        {
            return await _groupService.Add(addGroupDto);
        }

        [HttpGet]
        public async Task<Response<List<GroupDto>>> Get()
        {
            return await _groupService.Get();
        }

        [HttpGet("{groupId}")]
        public async Task<Response<GroupDto>> GetById(int groupId)
        {
            return await _groupService.GetById(groupId);
        }

        [HttpPut("{groupId}")]
        public async Task<Response<string>> Update(int groupId, UpdateGroupDto updateGroupDto)
        {
            return await _groupService.Update(groupId, updateGroupDto);
        }

        [HttpPatch("{groupId}/deactivate")]
        public async Task<Response<string>> Deactivate(int groupId)
        {
            return await _groupService.Deactivate(groupId);
        }

        [HttpGet("{groupId}/students")]
        public async Task<Response<GroupWithStudents>> GetWithStudents(int groupId)
        {
            return await _groupService.GetWithStudents(groupId);
        }
    }
}
