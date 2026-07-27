namespace TopicRegistrationService.DTOs.Topic
{
    public class StudentTopicDTO
    {
        public int TopicID { get; set; }
        public int CreatorID { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string CreatorName { get; set; } = "";

        public string? SupervisorName { get; set; }

        public string Status { get; set; } = "";
        //public bool IsJoined { get; set; }

        public int CurrentMember { get; set; }

        public int MaxMember { get; set; }
        public int GroupCount { get; set; }
        public int MaxGroup { get; set; }

        public bool IsLeader { get; set; }

        public bool Joined { get; set; }
        public bool HasGroupMembership { get; set; }

        public bool CanJoin { get; set; }

        public DateTime CreatedAt { get; set; }
        public string MyRole { get; set; } // Leader/Member
        // ===== Thông tin đợt đăng ký =====

        public int PeriodID { get; set; }

        public string PeriodName { get; set; } = "";

        public string? FacultyName { get; set; }
    }
}
