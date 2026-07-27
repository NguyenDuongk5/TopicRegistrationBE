    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;
    using TopicRegistrationAPI.DTOs;
    using TopicRegistrationRepo.Entity;
    using TopicRegistrationService.DTOs.Admin;
    using TopicRegistrationService.IService;
    using TopicRegistrationService.Service;

    namespace TopicRegistrationAPI.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class AdminController : ControllerBase
        {
            private readonly IAdminService _adminService;
            private readonly IUserService _userService;
            private readonly IWebHostEnvironment _environment;

            public AdminController(
                IAdminService adminService,
                IUserService userService,
                IWebHostEnvironment environment)
            {
                _adminService = adminService;
                _userService = userService;
                _environment = environment;
            }

        [HttpPost("upload-user-avatar")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadUserAvatar(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Vui lòng chọn ảnh đại diện." });

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(new { message = "Ảnh đại diện không được vượt quá 5 MB." });

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (!allowedExtensions.Contains(extension))
                return BadRequest(new { message = "Chỉ chấp nhận ảnh JPG, PNG hoặc WEBP." });

            var directory = Path.Combine(
                _environment.WebRootPath ??
                Path.Combine(_environment.ContentRootPath, "wwwroot"),
                "uploads",
                "avatars");

            Directory.CreateDirectory(directory);

            var fileName = $"user-{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(directory, fileName);

            await using var stream = System.IO.File.Create(filePath);
            await file.CopyToAsync(stream);

            return Ok(new { avatar = $"/uploads/avatars/{fileName}" });
        }
        // API Tạo người dùng mới (Dành riêng cho Admin khởi tạo tài khoản hệ thống)
        [HttpPost("create-user")]
            public async Task<IActionResult> CreateUser([FromBody] CreateUserDTO request)
            {
                if (request == null)
                    return BadRequest(new { message = "Dữ liệu không hợp lệ." });
                if (string.IsNullOrWhiteSpace(request.Username)
                    || string.IsNullOrWhiteSpace(request.FullName)
                    || string.IsNullOrWhiteSpace(request.Email)
                    || string.IsNullOrWhiteSpace(request.Password)
                    || string.IsNullOrWhiteSpace(request.ConfirmPassword)
                    || string.IsNullOrWhiteSpace(request.Role))
                    return BadRequest(new { message = "Vui lòng nhập đầy đủ các trường bắt buộc." });
                if (request.Password.Length < 6)
                    return BadRequest(new { message = "Mật khẩu phải có ít nhất 6 ký tự." });
                if (request.Password != request.ConfirmPassword)
                    return BadRequest(new { message = "Mật khẩu nhập lại không khớp." });
                if (request.Role != "Student"
                    && request.Role != "Lecturer"
                    && request.Role != "Admin")
                    return BadRequest(new { message = "Vai trò người dùng không hợp lệ." });

                var user = new User
                {
                    FacultyID = request.FacultyID,
                    Username = request.Username.Trim(),
                    Password = request.Password,
                    FullName = request.FullName.Trim(),
                    Email = request.Email.Trim(),
                    Phone = request.Phone?.Trim(),
                    Avatar = string.IsNullOrWhiteSpace(request.Avatar) ? null : request.Avatar.Trim(),
                    Role = request.Role,
                    Status = "Active"
                };

                var result = await _adminService.CreateUserAsync(user);

                if (result == "Thành công")
                    return Ok(new { message = "Tạo tài khoản thành công!" });

                return BadRequest(new { message = result });
            }

            // API Xem thống kê hệ thống (Chỉ Admin được xem)
            [HttpGet("system-stats")]
            public async Task<IActionResult> GetSystemStats()
            {
                var stats = await _adminService.GetSystemStatsAsync();
                return Ok(stats);
            }

            // 1. API Lấy danh sách Người dùng (Có tìm kiếm, lọc theo vai trò, phân trang)
            [HttpGet("users")]
            public async Task<IActionResult> GetUsers([FromQuery] AdminFilterParams filterParams)
            {
                var result = await _adminService.GetUsersAsync(filterParams);
                return Ok(result);
            }

            [HttpPut("users/{id}/lock")]
            public async Task<IActionResult> LockUser(int id)
            {
                var result = await _userService.LockAccount(id);
                if (result == "Người dùng không tồn tại")
                    return NotFound(new { message = result });

                UserPresenceTracker.MarkOffline(id);
                return Ok(new { message = result, status = "Locked" });
            }

            [HttpPut("users/{id}/unlock")]
            public async Task<IActionResult> UnlockUser(int id)
            {
                var result = await _userService.UnlockAccount(id);
                if (result == "Người dùng không tồn tại")
                    return NotFound(new { message = result });

                return Ok(new { message = result, status = "Active" });
            }

            // 2. API Lấy danh sách Đợt đăng ký (Có tìm kiếm, lọc trạng thái, phân trang)
            [HttpGet("periods")]
            public async Task<IActionResult> GetPeriods([FromQuery] AdminFilterParams filterParams)
            {
                var result = await _adminService.GetPeriodsAsync(filterParams);
                return Ok(result);
            }

            [HttpPut("periods/{id}/close")]
            public async Task<IActionResult> ClosePeriod(int id)
            {
                try
                {
                    var message = await _adminService.ClosePeriodAsync(id);
                    return Ok(new { message, status = "Closed" });
                }
                catch (Exception ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }

            [HttpPut("periods/{id}/open")]
            public async Task<IActionResult> OpenPeriod(int id)
            {
                try
                {
                    var message = await _adminService.OpenPeriodAsync(id);
                    return Ok(new { message, status = "Open" });
                }
                catch (Exception ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }

            // 3. API Lấy danh sách Đề tài (Có tìm kiếm, lọc trạng thái, phân trang)
            [HttpGet("topics")]
            public async Task<IActionResult> GetTopics([FromQuery] AdminFilterParams filterParams)
            {
                var result = await _adminService.GetTopicsAsync(filterParams);
                return Ok(result);
            }
            // 4. API Lấy chi tiết một Đề tài theo ID (Phục vụ nút Xem chi tiết ở FE)
            [HttpGet("topics/{id}")]
            public async Task<IActionResult> GetTopicDetails(int id)
            {
                // Gọi sang service để bốc dữ liệu đề tài kèm danh sách thành viên nhóm
                var topic = await _adminService.GetTopicDetailsAsync(id);

                if (topic == null)
                    return NotFound(new { message = $"Không tìm thấy đề tài với ID = {id}" });

                return Ok(topic);
            }
            // Lấy danh sách khoa
            [HttpGet("faculties")]
            public async Task<IActionResult> GetFaculties()
            {
                var result = await _adminService.GetFacultiesAsync();
                return Ok(result);
            }
        }
    }
