using Microsoft.AspNetCore.Mvc;
using TopicRegistrationService.DTOs.Period;
using TopicRegistrationService.DTOs.TopicPeriod;

namespace TopicRegistrationAPI.Controllers
{
    [ApiController]
    [Route("api/period")]
    public class PeriodController : ControllerBase
    {
        private readonly IPeriodService _service;

        public PeriodController(IPeriodService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetPeriods(int userId)
        {
            var result = await _service.GetPeriods(userId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePeriod([FromBody] CreatePeriodDTO dto)
        {
            try
            {
                var id = await _service.CreatePeriod(dto);

                return Ok(new
                {
                    message = "Tạo đợt đăng ký thành công.",
                    periodId = id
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

        [HttpPut("{periodId:int}/publish")]
        public async Task<IActionResult> Publish(int periodId, [FromQuery] int ownerId)
        {
            await _service.PublishPeriod(periodId, ownerId);
            return Ok(new { message = "Đã công khai đợt đăng ký." });
        }

        [HttpDelete("{periodId:int}")]
        public async Task<IActionResult> Delete(int periodId, [FromQuery] int ownerId)
        {
            await _service.DeleteDraftPeriod(periodId, ownerId);
            return Ok(new { message = "Đã xóa đợt đăng ký nháp." });
        }

    }
}
