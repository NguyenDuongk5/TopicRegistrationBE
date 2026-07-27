using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopicRegistrationService.DTOs.Attachment;

namespace TopicRegistrationService.IService
{
    public interface IFeedbackService
    {
        Task<IEnumerable<FeedbackDTO>> GetTopicFeedback(int topicId);
    }
}
