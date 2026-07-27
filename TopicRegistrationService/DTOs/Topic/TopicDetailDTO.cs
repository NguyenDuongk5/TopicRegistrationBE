using System;
using System.Collections.Generic;
using TopicRegistrationService.DTOs.Topic;
using TopicRegistrationService.DTOs.Group;

namespace TopicRegistrationService.DTOs.Topic
{
    public class TopicDetailDTO
    {
        public int TopicID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }
        public int MaxMember { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatorName { get; set; }
        public string SupervisorName { get; set; }
        public List<TopicMemberDTO> Members { get; set; }
        public int GroupCount { get; set; }
        public int MaxGroup { get; set; }
        public List<TopicGroupDTO> Groups { get; set; } = new();
    }
}
