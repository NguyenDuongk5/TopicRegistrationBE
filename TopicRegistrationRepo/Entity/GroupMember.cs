using System;
using System.ComponentModel.DataAnnotations;

namespace TopicRegistrationRepo.Entity
{
    public class GroupMember
    {
        [Key]
        public int GroupMemberID { get; set; }
        public int GroupID { get; set; }
        public int UserID { get; set; }
        public string Role { get; set; } = "Member";
        public string Status { get; set; } = "Pending";
        public DateTime JoinedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? LeftAt { get; set; }

        public TopicGroup Group { get; set; }
        public User User { get; set; }
    }
}
