using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TopicRegistrationRepo.Entity
{
    public class TopicPeriod
    {
        [Key]
        public int PeriodID { get; set; } 
        public int? FacultyID { get; set; } // Nếu NULL thì tức là Public toàn trường
        public bool IsPublic { get; set; } // 0 = Theo khoa, 1 = Public
        public string PeriodName { get; set; }
        public string Description { get; set; }
        public int MaxMember { get; set; }
        public int OwnerID { get; set; } // Giảng viên tạo đợt
        public string Status { get; set; } // Open, Locked, Closed
        public bool AllowProposal { get; set; } // True = được phép đề xuất đề tài
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        //public bool IsJoined { get; set; }        // Navigation properties
        public Faculty Faculty { get; set; }
        public ICollection<PeriodMember> PeriodMembers { get; set; }
        public ICollection<Topic> Topics { get; set; }
        [NotMapped]
        public User Owner { get; set; }
        [NotMapped]
        public string OwnerName { get; set; }
        [NotMapped]
        public string FacultyName { get; set; }
    }
}
