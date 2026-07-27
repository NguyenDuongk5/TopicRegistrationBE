using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TopicRegistrationRepo.Entity
{
    public class User
    {
        public int UserID { get; set; }

        public int? FacultyID { get; set; }

        public string Username { get; set; }

        [JsonIgnore]
        public string Password { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Avatar { get; set; }

        public string Role { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }


        // field nhận từ JOIN
        [NotMapped]
        public string FacultyName { get; set; }

        [NotMapped]
        public bool IsOnline { get; set; }

        [NotMapped]
        public DateTime? LastSeenAt { get; set; }
    }
}
