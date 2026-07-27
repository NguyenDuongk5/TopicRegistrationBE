using System;
using System.ComponentModel.DataAnnotations;

namespace TopicRegistrationRepo.Entity
{
    public class PeriodMember
    {
        [Key]
        public int MemberID { get; set; }
        public int PeriodID { get; set; }
        public int UserID { get; set; }
        public string MemberRole { get; set; } // Owner/Lecturer/Student
        public string Status { get; set; } // Joined/Left
        public DateTime JoinDate { get; set; }
        public DateTime? LeaveDate { get; set; }

        // Navigation properties
        public TopicPeriod TopicPeriod { get; set; }
        public User User { get; set; }
    }
}
