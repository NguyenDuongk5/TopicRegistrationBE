using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TopicRegistrationService.DTOs.User;
using TopicRegistrationService.IService;
using TopicRegistrationService.Service;

namespace TopicRegistrationAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IWebHostEnvironment _environment;

        public UserController(
            IUserService userService,
            IWebHostEnvironment environment)
        {
            _userService = userService;
            _environment = environment;
        }

        [HttpPost("profile/{id}/avatar")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadAvatar(
    int id,
    IFormFile file)
        {
            if (await _userService.GetProfile(id) == null)
                return NotFound(new { message = "Người dùng không tồn tại." });
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Vui lòng chọn ảnh đại diện." });
            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(new { message = "Ảnh đại diện không được vượt quá 5 MB." });

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowedExtensions.Contains(extension))
                return BadRequest(new { message = "Chỉ chấp nhận ảnh JPG, PNG hoặc WEBP." });

            var directory = Path.Combine(
                _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"),
                "uploads",
                "avatars");
            Directory.CreateDirectory(directory);

            var fileName = $"{id}-{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(directory, fileName);
            await using (var stream = System.IO.File.Create(filePath))
                await file.CopyToAsync(stream);

            return Ok(new { avatar = $"/uploads/avatars/{fileName}" });
        }

        [HttpGet("profile/{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var result = await _userService.GetProfile(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost("{id}/heartbeat")]
        public async Task<IActionResult> Heartbeat(int id)
        {
            var profile = await _userService.GetProfile(id);
            if (profile == null)
                return NotFound(new { message = "Người dùng không tồn tại." });
            if (profile.Status != "Active")
            {
                UserPresenceTracker.MarkOffline(id);
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    new { message = "Tài khoản đã bị khóa." });
            }

            UserPresenceTracker.MarkOnline(id);
            return Ok(new { isOnline = true, serverTime = DateTime.UtcNow });
        }

        [HttpPost("{id}/offline")]
        public IActionResult Offline(int id)
        {
            UserPresenceTracker.MarkOffline(id);
            return Ok(new { isOnline = false });
        }

        [HttpPut("profile/{id}")]
        public async Task<IActionResult> UpdateProfile(int id, [FromBody] UserProfileDTO dto)
        {
            try
            {
                var result = await _userService.UpdateProfile(id, dto);
                return Ok(new { message = "Cập nhật thông tin thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/lock")]
        public async Task<IActionResult> LockAccount(int id)
        {
            try
            {
                var result = await _userService.LockAccount(id);
                return Ok(new { message = "Đã khóa tài khoản" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/unlock")]
        public async Task<IActionResult> UnlockAccount(int id)
        {
            try
            {
                var result = await _userService.UnlockAccount(id);
                return Ok(new { message = "Đã mở khóa tài khoản" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
