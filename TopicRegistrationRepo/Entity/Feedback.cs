using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TopicRegistrationRepo.Entity
{
    public class Feedback
    {
        [Key]
        public int FeedbackID { get; set; }
        public int FileID { get; set; }
        public int LecturerID { get; set; }
        public User Lecturer { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        
    }
}
