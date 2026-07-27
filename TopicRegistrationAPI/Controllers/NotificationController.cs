using Microsoft.AspNetCore.Mvc;
using TopicRegistrationService.DTOs.Notification;
using TopicRegistrationService.IService;

namespace TopicRegistrationApi.Controllers
{
    [ApiController]
    [Route("api/notification")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationController(
            INotificationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] StudentNotificationSearchDTO search)
        {
            return Ok(await _service.GetNotifications(search));
        }

        [HttpPut("{id}/read")]
        public async Task<IActionResult> Read(
            int id,
            [FromQuery] int userId)
        {
            await _service.ReadNotification(id, userId);

            return Ok();
        }

        [HttpPut("read-all")]
        public async Task<IActionResult> ReadAll(
            [FromQuery] int userId)
        {
            await _service.ReadAll(userId);

            return Ok();
        }

        [HttpGet("count")]
        public async Task<IActionResult> Count(
            [FromQuery] int userId)
        {
            return Ok(await _service.CountUnread(userId));
        }
    }
}