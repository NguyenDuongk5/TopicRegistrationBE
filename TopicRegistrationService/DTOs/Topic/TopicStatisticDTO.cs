using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopicRegistrationService.DTOs.Topic
{
    public class TopicStatisticDTO
    {
        public int TotalTopics { get; set; }

        public int PendingTopics { get; set; }

        public int InProgressTopics { get; set; }

        public int CompletedTopics { get; set; }
    }
}
