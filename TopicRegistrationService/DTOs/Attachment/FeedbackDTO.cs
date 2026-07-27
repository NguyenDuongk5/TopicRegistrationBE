using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopicRegistrationService.DTOs.Attachment
{
    public class FeedbackDTO
    {
        public int FeedbackID { get; set; }

        public string Lecturer { get; set; }

        public string FileName { get; set; }

        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
