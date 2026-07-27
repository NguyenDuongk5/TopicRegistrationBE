namespace TopicRegistrationService.DTOs.Auth
{
    using System.Text.Json.Serialization;

    public class LoginDTO
    {
        public string Username { get; set; }

        public string Password { get; set; }
    }
}