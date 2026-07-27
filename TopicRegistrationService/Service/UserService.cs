using System;
using System.Threading.Tasks;
using TopicRegistrationRepo.Entity;
using TopicRegistrationRepo.Repo;
using TopicRegistrationService.DTOs.Auth;
using TopicRegistrationService.DTOs.User;
using TopicRegistrationService.IService;
using BCrypt.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace TopicRegistrationService.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _userRepo;   
        private readonly IConfiguration _configuration;
        private readonly INotificationService _notificationService;
        private static readonly Dictionary<string, string> otpStore = new();
        public UserService(
            IUserRepo userRepo,
            IConfiguration configuration,
            INotificationService notificationService)
        {
            _userRepo = userRepo;
            _configuration = configuration;
            _notificationService = notificationService;
        }


        public async Task<UserResponseDTO> AuthenticateAsync(LoginDTO loginDto)
        {
            var user = await _userRepo.GetByUsernameOrEmailAsync(loginDto.Username); 
            if (user == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
                return null;

            if (user.Status == "Locked")
                throw new InvalidOperationException(
                    "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.");
            if (user.Status != "Active")
                throw new InvalidOperationException(
                    "Tài khoản hiện không hoạt động. Vui lòng liên hệ quản trị viên.");

            return new UserResponseDTO
            {
                UserID = user.UserID,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role,
                Avatar = user.Avatar,
                FacultyName = user.FacultyName
            };
        }
        private async Task SendEmail(string toEmail, string otp)
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                "Hệ thống đăng ký đề tài",
                _configuration["EmailSettings:Email"]));

            email.To.Add(
                MailboxAddress.Parse(toEmail));

            email.Subject = "Mã OTP đặt lại mật khẩu";

            email.Body = new TextPart("plain")
            {
                Text = $"Mã OTP của bạn là: {otp}"
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _configuration["EmailSettings:Host"],
                int.Parse(_configuration["EmailSettings:Port"]),
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _configuration["EmailSettings:Email"],
                _configuration["EmailSettings:Password"]);

            await smtp.SendAsync(email);

            await smtp.DisconnectAsync(true);
        }


        public async Task<string> LogoutAsync()
        {
            // In a real implementation, this would invalidate the token
            return "Đăng xuất thành công";
        }

        public async Task<string> ForgotPasswordAsync(string email)
        {
            var user = await _userRepo.GetByEmailAsync(email);

            if (user == null)
                throw new Exception("Email không tồn tại trong hệ thống.");

            string otp = new Random()
                .Next(100000, 999999)
                .ToString();

            otpStore[email] = otp;

            await SendEmail(email, otp);

            return "Mã OTP đã được gửi đến email của bạn";
        }

        public async Task<string> ResetPasswordAsync(ResetPasswordDTO dto)
        {
            if (dto.NewPassword != dto.ConfirmPassword)
                throw new Exception("Mật khẩu xác nhận không khớp.");

            var user = await _userRepo.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("Email không tồn tại.");

            if (!otpStore.ContainsKey(dto.Email))
                throw new Exception("OTP không tồn tại.");

            if (otpStore[dto.Email] != dto.Token)
                throw new Exception("OTP không đúng.");

            string hash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            await _userRepo.ChangePasswordAsync(user.UserID, hash);

            otpStore.Remove(dto.Email);

            return "Đặt lại mật khẩu thành công";
        }

        public async Task<string> ChangePasswordAsync(ChangePasswordDTO dto)
        {
            var user = await _userRepo.GetByIdAsync(dto.UserId);

            if (user == null)
                return "Không tìm thấy tài khoản";


            bool check =
                BCrypt.Net.BCrypt.Verify(
                    dto.CurrentPassword,
                    user.Password
                );


            if (!check)
                return "Mật khẩu hiện tại không đúng";


            if (dto.NewPassword != dto.ConfirmPassword)
                return "Mật khẩu xác nhận không khớp";


            var newHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.NewPassword
                );


            await _userRepo.ChangePasswordAsync(
                dto.UserId,
                newHash
            );


            return "Đổi mật khẩu thành công";
        }
        public async Task<UserProfileDTO> GetProfile(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);

            if (user == null)
                return null;


            return new UserProfileDTO
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Avatar = user.Avatar,
                FacultyName = user.FacultyName,
                Role = user.Role,
                Status = user.Status
            };
        }

        public async Task<string> UpdateProfile(int id, UserProfileDTO dto)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null)
                throw new Exception("Người dùng không tồn tại");
            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new Exception("Họ và tên không được để trống");
            if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@'))
                throw new Exception("Email không hợp lệ");

            user.FullName = dto.FullName.Trim();
            user.Email = dto.Email.Trim();
            user.Phone = dto.Phone?.Trim();
            user.Avatar = dto.Avatar;
            user.UpdatedAt = DateTime.Now;

            await _userRepo.UpdateAsync(user);
            await _notificationService.CreateNotification(
                id,
                "Hồ sơ đã cập nhật",
                "Thông tin hồ sơ cá nhân của bạn đã được cập nhật thành công.");
            return "Cập nhật thông tin thành công";
        }

        public async Task<string> LockAccount(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null)
                return "Người dùng không tồn tại";

            user.Status = "Locked";
            await _userRepo.UpdateAsync(user);
            return "Đã khóa tài khoản";
        }

        public async Task<string> UnlockAccount(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null)
                return "Người dùng không tồn tại";

            user.Status = "Active";
            await _userRepo.UpdateAsync(user);
            return "Đã mở khóa tài khoản";
        }
    }
}
