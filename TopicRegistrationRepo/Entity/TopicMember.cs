using System;
using System.ComponentModel.DataAnnotations;
using TopicRegistrationRepo.Entity;

namespace TopicRegistrationRepo.Entity
{
    public class TopicMember
    {
        [Key]
        public int TopicMemberID { get; set; } 
        public int TopicID { get; set; }
        public int UserID { get; set; }
        public string Role { get; set; } // Leader, Member
        public string Status { get; set; } // Pending, Approved, Rejected, Left
        public DateTime JoinDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime? LeftDate { get; set; }
        
        // Navigation properties
        public Topic Topic { get; set; }
        public User User { get; set; }
    }
}
