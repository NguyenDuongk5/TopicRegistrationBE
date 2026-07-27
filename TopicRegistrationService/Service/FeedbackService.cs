using Dapper;
using TopicRegistration.Repo.Base;
using TopicRegistrationService.DTOs.Attachment;
using TopicRegistrationService.IService;


namespace TopicRegistrationService.Service
{
    public class FeedbackService : IFeedbackService
    {

        private readonly IDatabaseContext _context;


        public FeedbackService(
            IDatabaseContext context)
        {
            _context = context;
        }



        public async Task<IEnumerable<FeedbackDTO>> GetTopicFeedback(int topicId)
        {

            using var conn = _context.CreateConnection();


            var sql = @"

SELECT

    f.FeedbackID,

    u.FullName AS Lecturer,

    a.FileName,

    f.Comment,

    f.CreatedAt


FROM Feedback f


INNER JOIN Attachments a

ON f.FileID = a.FileID


INNER JOIN Users u

ON f.LecturerID = u.UserID


WHERE a.TopicID = @TopicID


ORDER BY f.CreatedAt DESC


";


            return await conn.QueryAsync<FeedbackDTO>(
                sql,
                new
                {
                    TopicID = topicId
                });

        }


    }
}