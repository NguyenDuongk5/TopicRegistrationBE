using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TopicRegistrationService.DTOs.TopicPeriod;
using TopicRegistrationService.IService;

namespace TopicRegistrationAPI.Controllers
{
    [ApiController]
    [Route("api/topicperiod")]
    public class TopicPeriodController : ControllerBase
    {
        private readonly ITopicPeriodService _topicPeriodService;

        public TopicPeriodController(ITopicPeriodService topicPeriodService)
        {
            _topicPeriodService = topicPeriodService;
        }

        [Authorize(Roles = "Lecturer,Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePeriodDTO dto)
        {
            try
            {
                var result = await _topicPeriodService.CreatePeriod(dto);
                return Ok(new { message = "Tạo đợt đăng ký thành công", periodId = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        //[Authorize(Roles = "Lecturer,Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreatePeriodDTO dto)
        {
            try
            {
                await _topicPeriodService.UpdatePeriod(id, dto);
                return Ok(new { message = "Cập nhật đợt đăng ký thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Lecturer,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, [FromQuery] int ownerId)
        {
            try
            {
                await _topicPeriodService.DeletePeriod(id, ownerId);
                return Ok(new { message = "Xóa đợt đăng ký thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Lecturer,Admin")]
        [HttpPut("{id}/lock")]
        public async Task<IActionResult> Lock(int id)
        {
            try
            {
                await _topicPeriodService.LockPeriod(id);
                return Ok(new { message = "Đã khóa đợt đăng ký" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Lecturer,Admin")]
        [HttpPut("{id}/unlock")]
        public async Task<IActionResult> Unlock(int id)
        {
            try
            {
                await _topicPeriodService.UnlockPeriod(id);
                return Ok(new { message = "Đã mở khóa đợt đăng ký" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Lecturer,Admin")]
        [HttpPut("{id}/toggle-proposals")]
        public async Task<IActionResult> ToggleProposals(int id)
        {
            try
            {
                var result = await _topicPeriodService.ToggleAllowProposals(id);
                return Ok(new { message = result ? "Đã bật đề xuất đề tài" : "Đã tắt đề xuất đề tài" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetStudentPeriods(int studentId,[FromQuery] StudentPeriodSearchDTO search)
        {
            Console.WriteLine($"Getting periods for student {studentId}");
            var result = await _topicPeriodService.GetStudentPeriods(studentId, search);
            Console.WriteLine($"Result count: {(result as IEnumerable<object>)?.Count() ?? 0}");
            return Ok(result);
        }

        [HttpGet("{periodId}")]
        public async Task<IActionResult> GetDetail(
            int periodId,
            [FromQuery] int studentId)
        {
            var result = await _topicPeriodService.GetPeriodDetail(periodId, studentId);
            return Ok(result);
        }

        
        [HttpPost("{periodId}/join/{studentId}")]
        public async Task<IActionResult> Join(int periodId, int studentId)
        {
            try
            {
                var result = await _topicPeriodService.JoinPeriod(periodId, studentId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpDelete("{periodId}/leave/{studentId}")]
        public async Task<IActionResult> Leave(
            int periodId,
            int studentId)
        {
            var result = await _topicPeriodService.LeavePeriod(periodId, studentId);
            return Ok(result);
        }

        [HttpGet("{periodId}/members")]
        public async Task<IActionResult> Members(
            int periodId,
            [FromQuery] string? keyword)
        {
            var result = await _topicPeriodService.GetPeriodMembers(periodId, keyword);
            return Ok(result);
        }
    }
}
