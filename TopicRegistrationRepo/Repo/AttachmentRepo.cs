using System.Collections.Generic;
using System.Threading.Tasks;
using TopicRegistration.Repo.Base;
using TopicRegistrationRepo.Entity;
using Dapper;

namespace TopicRegistrationRepo.Repo
{
    public class AttachmentRepo : BaseRepo, IAttachmentRepo
    {
        public AttachmentRepo(IDatabaseContext context) : base(context)
        {
        }

        public async Task<Attachment> GetByIdAsync(int id)
        {
            const string sql = "SELECT * FROM Attachments WHERE FileID = @id";
            return await QueryFirstAsync<Attachment>(sql, new { id });
        }

        public async Task<int> CreateAsync(Attachment attachment)
        {
            const string sql = @"INSERT INTO Attachments 
                (GroupID, UploaderID, FileName, FilePath, FileType, FileSize, Description)
                VALUES (@GroupID, @UploaderID, @FileName, @FilePath, @FileType, @FileSize, @Description);
                SELECT LAST_INSERT_ID();";
            
            return await ExecuteScalarAsync<int>(sql, attachment);
        }

        public async Task UpdateAsync(Attachment attachment)
        {
            const string sql = @"UPDATE Attachments SET 
                FileName = @FileName,
                FilePath = @FilePath,
                FileType = @FileType,
                FileSize = @FileSize,
                Description = @Description,
                UpdatedAt = @UpdatedAt
                WHERE FileID = @FileID";
            
            await ExecuteAsync(sql, attachment);
        }

        public async Task DeleteAsync(int id)
        {
            const string sql = "DELETE FROM Attachments WHERE FileID = @id";
            await ExecuteAsync(sql, new { id });
        }

        public async Task<Feedback> GetFeedbackByIdAsync(int id)
        {
            const string sql = "SELECT * FROM Feedback WHERE FeedbackID = @id";
            return await QueryFirstAsync<Feedback>(sql, new { id });
        }

        public async Task<int> CreateFeedbackAsync(Feedback feedback)
        {
            const string sql = @"INSERT INTO Feedback 
                (FileID, LecturerID, Comment)
                VALUES (@FileID, @LecturerID, @Comment);
                SELECT LAST_INSERT_ID();";
            
            return await ExecuteScalarAsync<int>(sql, feedback);
        }

        public async Task DeleteFeedbackAsync(int id)
        {
            const string sql = "DELETE FROM Feedback WHERE FeedbackID = @id";
            await ExecuteAsync(sql, new { id });
        }

        public async Task<IEnumerable<Attachment>> GetByLecturerIdAsync(int lecturerId)
        {
            const string sql = @"
        SELECT
            a.*,
            t.Title AS TopicTitle,
            g.GroupName,
            u.FullName AS UploaderName
        FROM Attachments a

        INNER JOIN TopicGroups g
            ON a.GroupID = g.GroupID

        INNER JOIN Topics t
            ON g.TopicID = t.TopicID

        LEFT JOIN Users u
            ON u.UserID = a.UploaderID

        WHERE t.SupervisorID = @lecturerId

        ORDER BY a.UpdatedAt DESC;
    ";

            return await QueryAsync<Attachment>(
                sql,
                new { lecturerId }
            );
        }

        public async Task<IEnumerable<Feedback>> GetFeedbacksByFileIdAsync(int fileId)
        {
            const string sql = @"
        SELECT
            f.*,

            u.UserID,
            u.FullName

        FROM Feedback f

        LEFT JOIN Users u
            ON u.UserID = f.LecturerID

        WHERE f.FileID = @fileId

        ORDER BY f.CreatedAt DESC;
    ";

            using var connection = Connection;

            return await connection.QueryAsync<Feedback, User, Feedback>(
                sql,
                (feedback, lecturer) =>
                {
                    feedback.Lecturer = lecturer;
                    return feedback;
                },
                new { fileId },
                splitOn: "UserID"
            );
        }
        public async Task<IEnumerable<Attachment>> GetByTopicIdAsync(int topicId)
        {
            const string sql = @"
        SELECT 
            a.*,

            u.UserID,
            u.FullName AS UploaderName,
            u.Email

        FROM Attachments a

        INNER JOIN Users u
        ON a.UploaderID = u.UserID

        INNER JOIN TopicGroups g
        ON a.GroupID = g.GroupID

        WHERE g.TopicID = @topicId
    ";

            return await QueryAsync<Attachment>(sql, new { topicId });
        }

        public async Task<IEnumerable<Attachment>> GetByGroupIdAsync(int groupId)
        {
            const string sql = @"
        SELECT
            a.*,
            u.FullName AS UploaderName
        FROM Attachments a
        INNER JOIN Users u ON a.UploaderID = u.UserID
        WHERE a.GroupID = @groupId
        ORDER BY a.UploadDate DESC;";

            return await QueryAsync<Attachment>(sql, new { groupId });
        }

    }
}
