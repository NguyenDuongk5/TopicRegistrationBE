using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TopicRegistrationRepo.Entity
{
    public class TopicGroup
    {
        [Key]
        public int GroupID { get; set; }
        public int TopicID { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public int MaxMember { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Topic Topic { get; set; }
        public ICollection<GroupMember> GroupMembers { get; set; }
    }
}
