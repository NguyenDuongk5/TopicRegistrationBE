using System;

namespace TopicRegistrationService.DTOs.Auth
{
    public class UserResponseDTO
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string? Avatar { get; set; }
        public string FacultyName { get; set; }
        public string Token { get; set; }
    }
}
