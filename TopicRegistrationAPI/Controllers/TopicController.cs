using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TopicRegistrationService.DTOs.Topic;
using TopicRegistrationService.IService;


namespace TopicRegistrationApi.Controllers
{
    [ApiController]
    [Route("api/topic")]
    public class TopicController : ControllerBase
    {
        private readonly ITopicService _topicService;

        public TopicController(ITopicService topicService)
        {
            _topicService = topicService;
        }

        // Danh sách đề tài của giảng viên
        [HttpGet("lecturer/{userId}")]
        public async Task<IActionResult> GetLecturerTopics(int userId)
        {
            var result = await _topicService.GetLecturerTopics(userId);
            return Ok(result);
        }

        // Duyệt đề tài
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> Approve(int id, [FromQuery] int lecturerId)
        {
            try
            {
                await _topicService.ApproveTopic(id, lecturerId);

                return Ok(new
                {
                    message = "Duyệt đề tài thành công."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // Từ chối đề tài
        [HttpPut("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            try
            {
                await _topicService.RejectTopic(id);

                return Ok(new
                {
                    message = "Đã từ chối đề tài."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
        [HttpPost("propose")]
        public async Task<IActionResult> CreateTopic(CreateTopicDTO dto)
        {
            try
            {
                var id = await _topicService.CreateTopic(dto);

                return Ok(new
                {
                    message = "Tạo đề tài thành công.",
                    topicId = id
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
        [HttpPut("{topicId:int}")]
        public async Task<IActionResult> UpdateTopic(
            int topicId,
            [FromQuery] int userId,
            [FromBody] UpdateTopicDTO dto)
        {
            try
            {
                await _topicService.UpdateTopic(topicId, userId, dto);
                return Ok(new { message = "Cập nhật đề tài thành công." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        // Danh sách thành viên đề tài
        [HttpGet("{topicId}/members")]
        public async Task<IActionResult> GetTopicMembers(int topicId)
        {
            try
            {
                var result =
                    await _topicService.GetTopicMembers(topicId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
        [HttpGet("{topicId:int}/groups")]
        public async Task<IActionResult> GetTopicGroups(
            int topicId,
            [FromServices] IGroupService groupService)
        {
            return Ok(await groupService.GetTopicGroups(topicId));
        }
        [HttpGet]
        public async Task<IActionResult> GetTopics( [FromQuery] StudentTopicSearchDTO search)
        {
            var result = await _topicService.GetTopics(search);

            return Ok(result);
        }
        [HttpGet("my/{studentId}")]
        public async Task<IActionResult> GetMyTopic(int studentId)
                {
                    var result =
                        await _topicService.GetMyTopics(studentId);

                    return Ok(result);
                }
                // Chi tiết đề tài
                [HttpGet("{topicId}")]
                public async Task<IActionResult> GetTopicDetail(int topicId)
                {
                    try
                    {
                        var result =
                            await _topicService.GetTopicDetail(topicId);


                        return Ok(result);
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new
                        {
                            message = ex.Message
                        });
                    }
                }
        [HttpGet("{topicId}/student")]
        public async Task<IActionResult> GetStudentTopicDetail(
    int topicId,
    [FromQuery] int studentId)
        {
            try
            {
                var result =
                    await _topicService.GetStudentTopicDetail(
                        topicId,
                        studentId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpDelete("{topicId}")]
        public async Task<IActionResult> DeleteTopic(
    int topicId,
    [FromQuery] int userId)
        {
            try
            {
                await _topicService.DeleteTopic(topicId, userId);
                return Ok(new { message = "Xóa đề tài thành công." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost("{topicId}/join")]
        public async Task<IActionResult> JoinTopic(
    int topicId,
    StudentJoinTopicDTO dto)
        {
            await _topicService.JoinTopic(
                topicId,
                dto.StudentID);

            return Ok("Tham gia đề tài thành công.");
        }
        [HttpPost("{topicId}/request")]
        public async Task<IActionResult> RequestJoinTopic(
    int topicId,
    StudentJoinTopicDTO dto)
        {
            await _topicService.RequestJoinTopic(
                topicId,
                dto.StudentID);

            return Ok("Đã gửi yêu cầu tham gia.");
        }
        [HttpDelete("request/{topicMemberId}")]
        public async Task<IActionResult> CancelRequest(
    int topicMemberId,
    [FromQuery] int studentId)
        {
            await _topicService.CancelJoinRequest(
                topicMemberId,
                studentId);

            return Ok("Đã hủy yêu cầu.");
        }
        [HttpDelete("{topicId}/leave")]
        public async Task<IActionResult> LeaveTopic(
    int topicId,
    [FromQuery] int studentId)
        {
            await _topicService.LeaveTopic(
                topicId,
                studentId);

            return Ok();
        }
        [HttpPut("member/{topicMemberId}/approve")]
        public async Task<IActionResult> ApproveRequest(
    int topicMemberId,
    [FromQuery] int leaderId)
        {
            await _topicService.ApproveJoinRequest(
                topicMemberId,
                leaderId);

            return Ok("Đã duyệt.");
        }

        [HttpPut("member/{topicMemberId}/reject")]
        public async Task<IActionResult> RejectRequest(
            int topicMemberId,
            [FromQuery] int leaderId)
        {
            await _topicService.RejectJoinRequest(
                topicMemberId,
                leaderId);

            return Ok("Đã từ chối.");
        }

        [HttpPut("member/{topicMemberId}/kick")]
        public async Task<IActionResult> KickMember(
            int topicMemberId,
            [FromQuery] int leaderId)
        {
            await _topicService.KickMember(
                topicMemberId,
                leaderId);

            return Ok("Đã loại thành viên.");
        }

        [HttpPut("member/transfer")]
        public async Task<IActionResult> TransferLeader(
            StudentTransferLeaderDTO dto)
        {
            await _topicService.TransferLeader(dto);

            return Ok("Chuyển Leader thành công.");
        }
        [HttpGet("{topicId}/pending-members")]
        public async Task<IActionResult> GetPendingMembers(
    int topicId,
    [FromQuery] int leaderId)
        {
            return Ok(await _topicService.GetPendingMembers(
                topicId,
                leaderId));
        }
        [HttpGet("{topicId}/permission")]
        public async Task<IActionResult> Permission(
    int topicId,
    [FromQuery] int studentId)
        {
            return Ok(await _topicService.GetTopicPermission(
                topicId,
                studentId));
        }
        [HttpGet("{topicId}/approved-members")]
        public async Task<IActionResult> ApprovedMembers(
    int topicId)
        {
            return Ok(await _topicService.GetApprovedMembers(topicId));
        }

        [Authorize(Roles = "Lecturer,Admin")]
        [HttpPut("{topicId}/complete")]
        public async Task<IActionResult> CompleteTopic(int topicId)
        {
            try
            {
                await _topicService.CompleteTopic(topicId);
                return Ok(new { message = "Đã đánh dấu đề tài hoàn thành" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        
    }
}
