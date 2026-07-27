using System.Collections.Generic;
using System.Threading.Tasks;
using TopicRegistration.Repo.Base;
using TopicRegistrationRepo.Entity;
using Dapper;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace TopicRegistrationRepo.Repo
{
    public class TopicPeriodRepo : BaseRepo, ITopicPeriodRepo
    {
        public TopicPeriodRepo(IDatabaseContext context) : base(context)
        {
        }

        public async Task<int?> GetUserFacultyAsync(int userId)
        {
            const string sql = "SELECT FacultyID FROM Users WHERE UserID = @userId";
            return await QueryFirstAsync<int?>(sql, new { userId });
        }

        public async Task<IEnumerable<PeriodMember>> GetPeriodMembersAsync(int periodId, string keyword)
        {
            const string sql = @"
                SELECT pm.*, u.* 
                FROM PeriodMembers pm
                JOIN Users u ON pm.UserID = u.UserID
                WHERE pm.PeriodID = @periodId
                AND (u.FullName LIKE CONCAT('%', @keyword, '%') OR @keyword IS NULL)
                AND pm.Status = 'Joined'";
            
            using (var connection = Connection)
            {
                return await connection.QueryAsync<PeriodMember, User, PeriodMember>(sql, 
                    (pm, u) => {
                        pm.User = u;
                        return pm;
                    },
                    new { periodId, keyword },
                    splitOn: "UserID");
            }
        }

        public async Task UpdateMemberAsync(PeriodMember member)
        {
            const string sql = @"UPDATE PeriodMembers SET 
                Status = @Status,
                LeaveDate = @LeaveDate
                WHERE MemberID = @MemberID";
            
            await ExecuteAsync(sql, member);
        }

        public async Task AddMemberAsync(PeriodMember member)
        {
            const string sql = @"INSERT INTO PeriodMembers 
                (PeriodID, UserID, MemberRole, Status, JoinDate)
                VALUES (@PeriodID, @UserID, @MemberRole, @Status, @JoinDate)";
            
            await ExecuteAsync(sql, member);
        }

        public async Task<TopicPeriod> GetByIdWithMembersAsync(int id)
        {
            using var connection = Connection;

            // 1. Lấy thông tin đợt đăng ký
            const string periodSql = @"
    SELECT
        tp.*,
        u.UserID,
        u.FullName,
        f.FacultyID,
        f.FacultyName
    FROM TopicPeriods tp
    LEFT JOIN Users u
        ON tp.OwnerID = u.UserID
    LEFT JOIN Faculties f
        ON tp.FacultyID = f.FacultyID
    WHERE tp.PeriodID = @id;
    ";

            var period = (await connection.QueryAsync<TopicPeriod, User, Faculty, TopicPeriod>(
                periodSql,
                (p, owner, faculty) =>
                {
                    p.Owner = owner;
                    p.OwnerName = owner?.FullName;
                    p.Faculty = faculty;
                    return p;
                },
                new { id },
                splitOn: "UserID,FacultyID"
            )).FirstOrDefault();

            if (period == null)
                return null;

            // 2. Thành viên đợt đăng ký
            const string memberSql = @"
        SELECT *
        FROM PeriodMembers
        WHERE PeriodID = @id;
    ";

            period.PeriodMembers = (await connection.QueryAsync<PeriodMember>(
                memberSql,
                new { id }
            )).ToList();

            // 3. Danh sách đề tài
            const string topicSql = @"
        SELECT
            t.*,
            creator.FullName AS CreatorName,
            supervisor.FullName AS SupervisorName
        FROM Topics t
        LEFT JOIN Users creator
            ON creator.UserID = t.CreatorID
        LEFT JOIN Users supervisor
            ON supervisor.UserID = t.SupervisorID
        WHERE t.PeriodID = @id;
    ";

            period.Topics = (await connection.QueryAsync<Topic>(
                topicSql,
                new { id }
            )).ToList();

            // 4. Thành viên đề tài
            const string topicMemberSql = @"
        SELECT tm.*
        FROM TopicMembers tm
        INNER JOIN Topics t
            ON t.TopicID = tm.TopicID
        WHERE t.PeriodID = @id;
    ";

            var topicMembers = (await connection.QueryAsync<TopicMember>(
                topicMemberSql,
                new { id }
            )).ToList();

            foreach (var topic in period.Topics)
            {
                topic.TopicMembers = topicMembers
                    .Where(x => x.TopicID == topic.TopicID)
                    .ToList();
            }

            return period;
        }
        public async Task<int> CreateAsync(TopicPeriod period)
        {
            const string sql = @"INSERT INTO TopicPeriods 
                (FacultyID, IsPublic, PeriodName, Description, MaxMember, OwnerID, Status, AllowProposal, StartDate, EndDate)
                VALUES (@FacultyID, @IsPublic, @PeriodName, @Description, @MaxMember, @OwnerID, @Status, @AllowProposal, @StartDate, @EndDate);
                SELECT LAST_INSERT_ID();";
            
            return await ExecuteScalarAsync<int>(sql, period);
        }

        public async Task<TopicPeriod> GetByIdAsync(int id)
        {
            const string sql = "SELECT * FROM TopicPeriods WHERE PeriodID = @id";
            return await QueryFirstAsync<TopicPeriod>(sql, new { id });
        }

        public async Task UpdateAsync(TopicPeriod period)
        {
            const string sql = @"UPDATE TopicPeriods SET 
                FacultyID = @FacultyID,
                IsPublic = @IsPublic,
                PeriodName = @PeriodName,
                Description = @Description,
                MaxMember = @MaxMember,
                Status = @Status,
                AllowProposal = @AllowProposal,
                StartDate = @StartDate,
                EndDate = @EndDate,
                UpdatedAt = @UpdatedAt
                WHERE PeriodID = @PeriodID";
            
            await ExecuteAsync(sql, period);
        }

        public async Task DeleteAsync(int id)
        {
            const string sql = "DELETE FROM TopicPeriods WHERE PeriodID = @id";
            await ExecuteAsync(sql, new { id });
        }


        public async Task<IEnumerable<TopicPeriod>> GetStudentPeriodsAsync(int studentId)
        {
            const string sql = @"

SELECT 
    p.*,
    f.FacultyID,
    f.FacultyName,

    CASE 
        WHEN EXISTS
        (
            SELECT 1
            FROM PeriodMembers pm
            WHERE pm.PeriodID = p.PeriodID
            AND pm.UserID = @studentId
            AND pm.Status = 'Joined'
        )
        THEN 1
        ELSE 0
    END AS IsJoined

FROM TopicPeriods p

LEFT JOIN Faculties f
ON p.FacultyID = f.FacultyID

WHERE p.Status = 'Open'

ORDER BY p.CreatedAt DESC;

";

            using var connection = Connection;


            var result = await connection.QueryAsync<TopicPeriod, Faculty, TopicPeriod>(
                sql,
                (period, faculty) =>
                {
                    period.Faculty = faculty;
                    return period;
                },
                new
                {
                    studentId
                },
                splitOn: "FacultyID"
            );


            return result;
        }
        private async Task<Faculty> GetFacultyForPeriod(int periodId)
        {
            const string sql = "SELECT f.* FROM Faculties f INNER JOIN TopicPeriods p ON f.FacultyID = p.FacultyID WHERE p.PeriodID = @periodId";
            return await QueryFirstAsync<Faculty>(sql, new { periodId });
        }

        private async Task<List<PeriodMember>> GetPeriodMembers(int periodId)
        {
            const string sql = "SELECT * FROM PeriodMembers WHERE PeriodID = @periodId";
            return (await QueryAsync<PeriodMember>(sql, new { periodId })).ToList();
        }

        private async Task<List<Topic>> GetTopicsForPeriod(int periodId)
        {
            const string sql = "SELECT * FROM Topics WHERE PeriodID = @periodId";
            return (await QueryAsync<Topic>(sql, new { periodId })).ToList();
        }
        
    }
}
