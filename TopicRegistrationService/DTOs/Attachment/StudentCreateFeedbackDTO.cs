using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopicRegistrationService.DTOs.Attachment
{
    public class StudentCreateFeedbackDTO
    {
        public int FileID { get; set; }

        public int LecturerID { get; set; }

        public string Comment { get; set; } = "";
    }
}