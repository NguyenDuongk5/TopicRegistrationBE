using Microsoft.AspNetCore.Mvc;
using TopicRegistrationService.DTOs.Group;
using TopicRegistrationService.IService;

namespace TopicRegistrationApi.Controllers
{
    [ApiController]
    [Route("api/group")]
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateGroupDTO dto)
        {
            var id = await _groupService.CreateGroup(dto);
            return Ok(new { message = "Tạo nhóm thành công.", groupId = id });
        }

        [HttpGet("{groupId:int}")]
        public async Task<IActionResult> Detail(int groupId) =>
            Ok(await _groupService.GetGroupDetail(groupId));

        [HttpGet("{groupId:int}/requests")]
        public async Task<IActionResult> Requests(int groupId, [FromQuery] int leaderId) =>
            Ok(await _groupService.GetPendingRequests(groupId, leaderId));

        [HttpGet("student/{studentId:int}/active")]
        public async Task<IActionResult> ActiveMembership(
            int studentId,
            [FromQuery] int periodId)
        {
            var membership = await _groupService.GetActiveMembership(studentId, periodId);
            return Ok(membership);
        }

        [HttpPost("{groupId:int}/request")]
        public async Task<IActionResult> RequestJoin(int groupId, JoinGroupDTO dto)
        {
            var id = await _groupService.RequestJoin(groupId, dto.StudentID);
            return Ok(new { message = "Đã gửi yêu cầu tham gia nhóm.", groupMemberId = id });
        }

        [HttpPut("member/{groupMemberId:int}/approve")]
        public async Task<IActionResult> Approve(int groupMemberId, [FromQuery] int leaderId)
        {
            await _groupService.ApproveRequest(groupMemberId, leaderId);
            return Ok(new { message = "Đã duyệt thành viên." });
        }

        [HttpPut("member/{groupMemberId:int}/reject")]
        public async Task<IActionResult> Reject(int groupMemberId, [FromQuery] int leaderId)
        {
            await _groupService.RejectRequest(groupMemberId, leaderId);
            return Ok(new { message = "Đã từ chối yêu cầu." });
        }

        [HttpDelete("member/{groupMemberId:int}/request")]
        public async Task<IActionResult> Cancel(int groupMemberId, [FromQuery] int studentId)
        {
            await _groupService.CancelRequest(groupMemberId, studentId);
            return Ok(new { message = "Đã hủy yêu cầu." });
        }

        [HttpDelete("{groupId:int}/leave")]
        public async Task<IActionResult> Leave(int groupId, [FromQuery] int studentId)
        {
            await _groupService.LeaveGroup(groupId, studentId);
            return Ok(new { message = "Đã rời nhóm." });
        }

        [HttpPut("member/{groupMemberId:int}/kick")]
        public async Task<IActionResult> Kick(int groupMemberId, [FromQuery] int leaderId)
        {
            await _groupService.KickMember(groupMemberId, leaderId);
            return Ok(new { message = "Đã loại thành viên." });
        }

        [HttpPut("{groupId:int}/transfer-leader")]
        public async Task<IActionResult> TransferLeader(
            int groupId,
            TransferGroupLeaderDTO dto)
        {
            await _groupService.TransferLeader(groupId, dto);
            return Ok(new { message = "Chuyển trưởng nhóm thành công." });
        }

        [HttpDelete("{groupId:int}")]
        public async Task<IActionResult> Delete(int groupId, [FromQuery] int ownerId)
        {
            await _groupService.DeleteGroup(groupId, ownerId);
            return Ok(new { message = "Xóa nhóm thành công." });
        }
    }
}
