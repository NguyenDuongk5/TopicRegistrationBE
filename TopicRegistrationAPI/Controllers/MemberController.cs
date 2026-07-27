using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using TopicRegistrationService.DTOs.Topic;
using TopicRegistrationService.IService;

namespace TopicRegistrationAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        // Sinh viên gửi yêu cầu xin vào nhóm
        [HttpPost("join-request")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> JoinRequest([FromBody] JoinRequestDTO dto)
        {
            var studentIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (studentIdStr == null) return Unauthorized();

            var result = await _memberService.RequestToJoinTopicAsync(int.Parse(studentIdStr), dto);
            if (result == "Thành công") return Ok(new { message = "Gửi yêu cầu tham gia nhóm thành công, đang chờ trưởng nhóm duyệt!" });
            return BadRequest(new { message = result });
        }

        // Trưởng nhóm duyệt thành viên
        [HttpPost("approve-member/{memberId}")]
        public async Task<IActionResult> ApproveMember(int memberId, [FromQuery] string action)
        {
            var leaderIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (leaderIdStr == null) return Unauthorized();

            var result = await _memberService.ApproveMemberAsync(int.Parse(leaderIdStr), memberId, action);
            if (result == "Thành công") return Ok(new { message = "Xử lý thành viên thành công!" });
            return BadRequest(new { message = result });
        }
    }
}