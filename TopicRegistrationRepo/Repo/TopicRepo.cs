using System.Collections.Generic;
using System.Threading.Tasks;
using TopicRegistration.Repo.Base;
using TopicRegistrationRepo.Entity;
using Dapper;
namespace TopicRegistrationRepo.Repo
{
    public class TopicRepo : BaseRepo, ITopicRepo
    {
        public TopicRepo(IDatabaseContext context) : base(context)
        {
        }

        public async Task<int> CreateAsync(Topic topic)
        {
            const string sql = @"INSERT INTO Topics 
                (PeriodID, CreatorID, Title, Description, MaxMember, MaxGroup, Status, CreatedAt, UpdatedAt, SupervisorID)
                VALUES (@PeriodID, @CreatorID, @Title, @Description, @MaxMember, @MaxGroup, @Status, @CreatedAt, @UpdatedAt, @SupervisorID);
                SELECT LAST_INSERT_ID();";
            
            return await ExecuteScalarAsync<int>(sql, topic);
        }

        public async Task<Topic> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT
                    t.*,

                    c.UserID,
                    c.FullName,
                    c.Role,


                    s.UserID,
                    s.FullName

                FROM Topics t

                LEFT JOIN Users c
                    ON t.CreatorID = c.UserID

                LEFT JOIN Users s
                    ON t.SupervisorID = s.UserID

                WHERE t.TopicID = @id;
                ";

            using var connection = Connection;

            var result = await connection.QueryAsync<Topic, User, User, Topic>(
                sql,
                (topic, creator, supervisor) =>
                {
                    topic.Creator = creator;
                    topic.Supervisor = supervisor;

                    topic.CreatorName = creator?.FullName;
                    topic.SupervisorName = supervisor?.FullName;

                    return topic;
                },
                new { id },
                splitOn: "UserID,UserID"
            );

            return result.FirstOrDefault();
        }

        public async Task UpdateAsync(Topic topic)
        {
            const string sql = @"
        UPDATE Topics SET

        Title = @Title,

        Description = @Description,

        MaxMember = @MaxMember,

        MaxGroup = @MaxGroup,

        Status = @Status,

        SupervisorID = @SupervisorID,

        ReviewerID = @ReviewerID,

        UpdatedAt = @UpdatedAt

        WHERE TopicID = @TopicID
    ";

            await ExecuteAsync(sql, topic);
        }
        public async Task DeleteAsync(int topicId)
        {
            const string sql = @"
DELETE FROM TopicMembers WHERE TopicID = @topicId;
DELETE FROM Topics WHERE TopicID = @topicId;";

            await ExecuteAsync(sql, new { topicId });
        }
        public async Task UpdateStatusAsync(int topicID, string status)
        {
            const string sql = @"
        UPDATE Topics
        SET Status = @Status,
            UpdatedAt = @UpdatedAt
        WHERE TopicID = @TopicID";

            await ExecuteAsync(sql, new
            {
                TopicID = topicID,
                Status = status,
                UpdatedAt = DateTime.Now
            });
        }

        public async Task<int> CountTopicsAsync(
            int periodId,
            int studentId,
            string keyword,
            string status,
            bool myTopic)
        {
            const string sql = @"
        SELECT COUNT(DISTINCT t.TopicID)
        FROM Topics t
        LEFT JOIN TopicMembers tm
            ON t.TopicID = tm.TopicID
            AND tm.UserID = @studentId
            AND tm.Status = 'Approved'
        WHERE t.PeriodID = @periodId
          AND (@keyword = '' OR t.Title LIKE CONCAT('%', @keyword, '%'))
          AND (@status = '' OR t.Status = @status)
          AND (@myTopic = 0 OR tm.UserID IS NOT NULL);";

            return await ExecuteScalarAsync<int>(sql, new
            {
                periodId,
                studentId,
                keyword,
                status,
                myTopic
            });

        }
        public async Task<IEnumerable<MyTopic>> GetTopicsByStudentAsync(int studentId)
        {
            const string sql = @"
SELECT DISTINCT
    t.TopicID,
    t.PeriodID,
    t.CreatorID,
    t.Title,
    t.Description,
    t.Status,
    t.MaxMember,
    t.MaxGroup,
    t.CreatedAt,

    creator.FullName AS CreatorName,

    supervisor.FullName AS SupervisorName,

    p.PeriodName,

    f.FacultyName

FROM Topics t

LEFT JOIN TopicMembers tm
    ON tm.TopicID = t.TopicID

LEFT JOIN Users creator
    ON creator.UserID = t.CreatorID

LEFT JOIN Users supervisor
    ON supervisor.UserID = t.SupervisorID

LEFT JOIN TopicPeriods p
    ON p.PeriodID = t.PeriodID

LEFT JOIN Faculties f
    ON f.FacultyID = p.FacultyID

WHERE
    t.CreatorID = @studentId
    OR
    (
        tm.UserID = @studentId
        AND tm.Status = 'Approved'
    )

ORDER BY t.CreatedAt DESC;
";


            return await QueryAsync<MyTopic>(
                sql,
                new { studentId }
            );
        }
        public async Task AddMemberAsync(TopicMember member)
        {
            const string sql = @"INSERT INTO TopicMembers 
                (TopicID, UserID, Role, Status, JoinDate)
                VALUES (@TopicID, @UserID, @Role, @Status, @JoinDate)";
            
            await ExecuteAsync(sql, member);
        }
        public async Task<IEnumerable<Topic>> GetTopicsAsync(
    int periodId,
    int studentId,
    string keyword,
    string status,
    bool myTopic,
    int pageSize,
    int pageNumber)
        {
            const string sql = @"
            SELECT DISTINCT
    t.*,

    creator.FullName AS CreatorName,

    supervisor.FullName AS SupervisorName,

    p.PeriodName,

    f.FacultyName

FROM Topics t

LEFT JOIN Users creator
    ON creator.UserID = t.CreatorID

LEFT JOIN Users supervisor
    ON supervisor.UserID = t.SupervisorID

LEFT JOIN TopicPeriods p
    ON p.PeriodID = t.PeriodID

LEFT JOIN Faculties f
    ON f.FacultyID = p.FacultyID

LEFT JOIN TopicMembers tm
    ON tm.TopicID = t.TopicID
    AND tm.UserID = @studentId
    AND tm.Status='Approved'

WHERE t.PeriodID=@periodId
AND (@keyword='' OR t.Title LIKE CONCAT('%',@keyword,'%'))
AND (@status='' OR t.Status=@status)
AND (@myTopic=0 OR tm.UserID IS NOT NULL)

ORDER BY t.CreatedAt DESC

LIMIT @pageSize OFFSET @offset;";

            var offset = (pageNumber - 1) * pageSize;

            return await QueryAsync<Topic>(
                sql,
                new
                {
                    periodId,
                    studentId,
                    keyword = keyword ?? "",
                    status = status ?? "",
                    myTopic,
                    pageSize,
                    offset
                });
        }

        public async Task<List<TopicMember>> GetTopicMembersAsync(int topicId)
        {
            const string sql = @"
            SELECT
                tm.*,
                u.*
            FROM TopicMembers tm
            INNER JOIN Users u
                ON tm.UserID = u.UserID
            WHERE tm.TopicID = @topicId
            AND tm.Status = 'Approved'

            ORDER BY tm.JoinDate;
            ";

            using var connection = Connection;

            var result = await connection.QueryAsync<TopicMember, User, TopicMember>(
                sql,
                (member, user) =>
                {
                    member.User = user;
                    return member;
                },
                new { topicId },
                splitOn: "UserID"
            );

            return result.ToList();
        }
        public async Task LeaveTopicAsync(int topicId, int studentId)
        {
            const string sql = @"
                UPDATE TopicMembers
                SET
                    Status = 'Left',
                    LeftDate = NOW()
                WHERE
                    TopicID = @topicId
                    AND UserID = @studentId
                    AND Status = 'Approved';
            ";

            await ExecuteAsync(sql, new
            {
                topicId,
                studentId
            });
        }
        public async Task LeaveTopicMember(int topicId, int userId)
        {
            const string sql = @"
        UPDATE TopicMembers
        SET Status = 'Left',
            LeftDate = NOW()
        WHERE TopicID = @topicId
          AND UserID = @userId
          AND Status = 'Approved';
    ";

            await ExecuteAsync(sql, new
            {
                topicId,
                userId
            });
        }
        public async Task UpdateTopicMemberRole(TopicMember member)
        {
            const string sql = @"
        UPDATE TopicMembers
        SET Role = @Role
        WHERE TopicMemberID = @TopicMemberID
    ";

            await ExecuteAsync(sql, member);
        }
        public async Task<IEnumerable<Topic>> GetLecturerTopics(int userId)
        {
            const string sql = @"
                    SELECT
                        t.*,

                        creator.FullName AS CreatorName,

                        supervisor.FullName AS SupervisorName,
            creator.Role AS CreatorRole,

                        p.PeriodName,

                        f.FacultyName,
                        t.CreatorID

                    FROM Topics t

                    LEFT JOIN Users creator
                        ON creator.UserID = t.CreatorID

                    LEFT JOIN Users supervisor
                        ON supervisor.UserID = t.SupervisorID

                    LEFT JOIN TopicPeriods p
                        ON p.PeriodID = t.PeriodID

                    LEFT JOIN Faculties f
                        ON f.FacultyID = p.FacultyID

                    WHERE
                        t.CreatorID = @userId
                        OR t.SupervisorID = @userId
                OR p.OwnerID = @userId

                    ORDER BY t.CreatedAt DESC;
                ";

            return await QueryAsync<Topic>(
                sql,
                new { userId }
            );
        }
        public async Task ApproveAsync(int topicId, int supervisorId)
        {
            const string sql = @"
        UPDATE Topics
        SET 
            Status = 'InProgress',
            SupervisorID = @SupervisorID,
            UpdatedAt = @UpdatedAt
        WHERE TopicID = @TopicID";

            await ExecuteAsync(sql, new
            {
                TopicID = topicId,
                SupervisorID = supervisorId,
                UpdatedAt = DateTime.Now
            });
        }
        public async Task<bool> HasLeader(int topicId)
        {
            const string sql = @"
        SELECT COUNT(*)
        FROM TopicMembers
        WHERE TopicID = @topicId
        AND Role = 'Leader'
        AND Status = 'Approved'";

            var count = await Connection.ExecuteScalarAsync<int>(
                sql,
                new { topicId });

            return count > 0;
        }
        public async Task<int> GetOwnerIdByPeriod(int periodId)
        {
            const string sql = @"
        SELECT OwnerID
        FROM TopicPeriods
        WHERE PeriodID = @periodId";

            return await Connection.ExecuteScalarAsync<int>(
                sql,
                new { periodId });
        }
        public async Task<bool> HasProposedTopicAsync(int studentId, int periodId)
        {
            const string sql = @"
                SELECT EXISTS(
                    SELECT 1 FROM Topics
                    WHERE PeriodID = @periodId AND CreatorID = @studentId
                );";
            return await ExecuteScalarAsync<bool>(sql, new { studentId, periodId });
        }

        public async Task<bool> HasActiveTopicMembershipAsync(int studentId, int periodId)
        {
            const string sql = @"
                SELECT EXISTS(
                    SELECT 1
                    FROM TopicMembers tm
                    INNER JOIN Topics t ON t.TopicID = tm.TopicID
                    WHERE tm.UserID = @studentId
                      AND t.PeriodID = @periodId
                      AND tm.Status IN ('Pending', 'Approved')
                );";
            return await ExecuteScalarAsync<bool>(sql, new { studentId, periodId });
        }

        public async Task<int?> GetActiveTopicIdAsync(int studentId, int periodId)
        {
            const string sql = @"
                SELECT tm.TopicID
                FROM TopicMembers tm
                INNER JOIN Topics t ON t.TopicID = tm.TopicID
                WHERE tm.UserID = @studentId
                  AND t.PeriodID = @periodId
                  AND tm.Status IN ('Pending', 'Approved')
                ORDER BY CASE WHEN tm.Status = 'Approved' THEN 0 ELSE 1 END
                LIMIT 1;";

            return await QueryFirstAsync<int?>(sql, new { studentId, periodId });
        }
    }
}
