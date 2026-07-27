namespace TopicRegistrationService.DTOs.Topic
{
    public class StudentTopicPermissionDTO
    {
        public bool IsLeader { get; set; }

        public bool IsMember { get; set; }

        public bool IsCreator { get; set; }

        public bool CanEdit { get; set; }

        public bool CanDelete { get; set; }

        public bool CanLeave { get; set; }

        public bool CanUpload { get; set; }

        public bool CanApproveMember { get; set; }
    }
}