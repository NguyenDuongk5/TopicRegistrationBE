using Dapper;
using TopicRegistration.Repo.Base;
using TopicRegistration.Service.Base;
using TopicRegistrationService.DTOs.Notification;
using TopicRegistrationService.IService;

namespace TopicRegistrationService.Service
{
    public class NotificationService : INotificationService
    {
        private readonly IDatabaseContext _context;

        public NotificationService(IDatabaseContext context)
        {
            _context = context;
        }
        public async Task<PaginationResult<StudentNotificationDTO>>
GetNotifications(StudentNotificationSearchDTO search)
        {
            using var connection = _context.CreateConnection();

            var sql = @"

SELECT

NotificationID,

Title,

Content,

IsRead,

CreatedAt

FROM Notifications

WHERE UserID=@user

";

            if (search.IsRead != null)
            {
                sql += " AND IsRead=@read ";
            }

            var countSql = $"SELECT COUNT(*) FROM ({sql}) x";

            var total = await connection.ExecuteScalarAsync<int>(
                countSql,
                new
                {
                    user = search.UserID,
                    read = search.IsRead
                });

            sql += @"

ORDER BY CreatedAt DESC

LIMIT @offset,@size

";

            var data = await connection.QueryAsync<StudentNotificationDTO>(
                sql,
                new
                {
                    user = search.UserID,
                    read = search.IsRead,
                    offset = (search.PageNumber - 1) * search.PageSize,
                    size = search.PageSize
                });

            return new PaginationResult<StudentNotificationDTO>()
            {
                PageNumber = search.PageNumber,
                PageSize = search.PageSize,
                TotalRecord = total,
                Items = data
            };
        }
        public async Task ReadNotification(
    int notificationId,
    int userId)
        {
            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(@"

UPDATE Notifications

SET IsRead=1

WHERE

NotificationID=@id

AND UserID=@user

",
        new
        {
            id = notificationId,
            user = userId
        });
        }
        public async Task ReadAll(
    int userId)
        {
            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(@"

UPDATE Notifications

SET IsRead=1

WHERE UserID=@user

",
        new
        {
            user = userId
        });
        }
        public async Task<int> CountUnread(
    int userId)
        {
            using var connection = _context.CreateConnection();

            return await connection.ExecuteScalarAsync<int>(@"

SELECT COUNT(*)

FROM Notifications

WHERE

UserID=@user

AND IsRead=0

",
        new
        {
            user = userId
        });
        }
        public async Task CreateNotification(
    int userId,
    string title,
    string content)
        {
            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(@"
        INSERT INTO Notifications
        (
            UserID,
            Title,
            Content,
            IsRead,
            CreatedAt
        )
        VALUES
        (
            @userId,
            @title,
            @content,
            0,
            NOW()
        );
    ",
            new
            {
                userId,
                title,
                content
            });
        }
    }
}