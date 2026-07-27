    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    namespace TopicRegistrationRepo.Entity
    {
        public class Topic
        {
            [Key]
            public int TopicID { get; set; }
            public string? CreatorName { get; set; }

            public string? SupervisorName { get; set; }
            public int PeriodID { get; set; }
            public int CreatorID { get; set; } // Người tạo (Giảng viên hoặc Sinh viên)
            public int? ReviewerID { get; set; } // Chủ đợt duyệt
            public int? SupervisorID { get; set; } // Giảng viên hướng dẫn đề tài
            public string Title { get; set; }
            public string Description { get; set; }
            public int MaxMember { get; set; }
            public int MaxGroup { get; set; }
            public string Status { get; set; } // Pending, Rejected, InProgress, Completed
            public DateTime CreatedAt { get; set; }
            public DateTime? UpdatedAt { get; set; }
        
            // Navigation properties
            public User Creator { get; set; }
            public User Supervisor { get; set; }
            public ICollection<TopicMember> TopicMembers { get; set; }
            public ICollection<TopicGroup> TopicGroups { get; set; }
        // Không có trong bảng Topics
        public string? PeriodName { get; set; }

        // Không có trong bảng Topics
        public string? FacultyName { get; set; }
        public string? CreatorRole { get; set; }
        public DateTime? ReviewDate { get; set; }

    }
}
