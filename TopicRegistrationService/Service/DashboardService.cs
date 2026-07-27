using Dapper;
using TopicRegistration.Repo.Base;
using TopicRegistrationService.DTOs.Dashboard;
using TopicRegistrationService.DTOs.Notification;
using TopicRegistrationService.DTOs.Topic;
using TopicRegistrationService.DTOs.TopicPeriod;
using TopicRegistrationService.IService;


namespace TopicRegistrationService.Service
{
    public class DashboardService : IDashboardService
    {

        private readonly IDatabaseContext _context;
        private readonly ITopicService _topicService;


        public DashboardService(
            IDatabaseContext context,
            ITopicService topicService
        )
        {
            _context = context;
            _topicService = topicService;
        }

        public async Task<DashboardDTO> GetLecturerDashboard(int lecturerId)
        {


            var statisticSql = @"

                SELECT

                (
                    SELECT COUNT(*)
                    FROM TopicPeriods
                    WHERE OwnerID=@lecturerId
                ) AS OpenPeriod,

                (
                    SELECT COUNT(*)
                    FROM Topics
                    WHERE SupervisorID=@lecturerId
                ) AS TotalTopic,

                (
                    SELECT COUNT(*)
                    FROM Topics t
                    INNER JOIN TopicPeriods p
                        ON t.PeriodID=p.PeriodID
                    WHERE p.OwnerID=@lecturerId
                ) AS TotalPeriodTopic,

                (
                    SELECT COUNT(*)
                    FROM Topics t
                    INNER JOIN TopicPeriods p
                        ON t.PeriodID=p.PeriodID
                    WHERE
                        p.OwnerID=@lecturerId
                        AND t.Status='Pending'
                ) AS PendingTopic;

                            ";

            using var connection = _context.CreateConnection();

            var statistic =
                await connection
                .QueryFirstAsync<DashboardStatisticDTO>(
                    statisticSql,
                    new
                    {
                        lecturerId
                    });



            var periodSql = @"

                                SELECT

                tp.PeriodID,

                tp.PeriodName,

                u.FullName Creator,

                tp.StartDate,

                tp.Status

                FROM TopicPeriods tp

                INNER JOIN Users u
                ON tp.OwnerID=u.UserID

                WHERE tp.FacultyID=
                (
                    SELECT FacultyID
                    FROM Users
                    WHERE UserID=@lecturerId
                )

                ORDER BY tp.CreatedAt DESC

                LIMIT 4;

                            ";


            var periods = await connection.QueryAsync<RecentPeriodDTO>(
            periodSql,
            new
            {
                lecturerId
            });




            var pendingSql = @"

            SELECT

                t.TopicID,

                u.FullName AS UserName,

                u.Role AS Role,

                t.Title AS Title,

                tp.PeriodName AS PeriodName

            FROM Topics t

            INNER JOIN Users u
                ON t.CreatorID = u.UserID

            INNER JOIN TopicPeriods tp
                ON t.PeriodID = tp.PeriodID

            WHERE
                tp.OwnerID = @lecturerId
                AND t.Status = 'Pending'

            ORDER BY t.CreatedAt DESC

            LIMIT 4;



            ";

            var pending =
                await connection
                .QueryAsync<PendingTopicDTO>(
                    pendingSql,
                    new
                    {
                        lecturerId
                    });



            return new DashboardDTO
            {
                Statistic = statistic,
                RecentPeriods = periods.ToList(),
                PendingTopics = pending.ToList()
            };


        }

        public async Task<StudentDashboardDTO>GetStudentDashboard(int studentId)
        {
            using var connection = _context.CreateConnection();

            var statistic = await connection.QueryFirstAsync<StudentDashboardStatisticDTO>(@"

SELECT

(
SELECT COUNT(*)

FROM PeriodMembers

WHERE

UserID=@student

AND Status='Joined'

) JoinedPeriod,

(
SELECT COUNT(*)

FROM TopicMembers

WHERE

UserID=@student

AND Status='Approved'

) JoinedTopic,

(
SELECT COUNT(*)

FROM Topics

WHERE

CreatorID=@student

AND Status='Pending'

) PendingTopic,

(
SELECT COUNT(*)

FROM Notifications

WHERE

UserID=@student

AND IsRead=0

) UnreadNotification

",
        new
        {
            student = studentId
        });
            var periods =
    (await connection.QueryAsync<StudentPeriodDTO>(@"

SELECT

tp.PeriodID,

tp.PeriodName,

tp.Description,

u.FullName AS OwnerName,

tp.StartDate,

tp.EndDate,

tp.Status,

tp.AllowProposal,

tp.IsPublic,

f.FacultyName,

tp.MaxMember,

(SELECT COUNT(*)
 FROM PeriodMembers pm
 WHERE pm.PeriodID = tp.PeriodID
   AND pm.Status = 'Joined') AS CurrentMember,

(SELECT COUNT(*)
 FROM Topics t
 WHERE t.PeriodID = tp.PeriodID) AS TopicCount,

EXISTS(
 SELECT 1 FROM PeriodMembers mine
 WHERE mine.PeriodID = tp.PeriodID
   AND mine.UserID = @student
   AND mine.Status = 'Joined'
) AS IsJoined,

EXISTS(
 SELECT 1 FROM PeriodMembers mine
 WHERE mine.PeriodID = tp.PeriodID
   AND mine.UserID = @student
   AND mine.Status = 'Joined'
) AS Joined,

(
 tp.Status = 'Open'
 AND NOW() BETWEEN tp.StartDate AND tp.EndDate
 AND (SELECT COUNT(*) FROM PeriodMembers pm
      WHERE pm.PeriodID = tp.PeriodID AND pm.Status = 'Joined') < tp.MaxMember
 AND NOT EXISTS(
   SELECT 1 FROM PeriodMembers mine
   WHERE mine.PeriodID = tp.PeriodID
     AND mine.UserID = @student
     AND mine.Status = 'Joined'
 )
) AS CanJoin

FROM TopicPeriods tp

INNER JOIN Users u

ON u.UserID=tp.OwnerID

LEFT JOIN Faculties f

ON tp.FacultyID=f.FacultyID

WHERE

tp.Status='Open'

ORDER BY tp.CreatedAt DESC

LIMIT 4;

", new { student = studentId })).ToList();
            var allMyTopics =
                await _topicService.GetMyTopics(studentId) as IEnumerable<StudentTopicDTO>
                ?? Enumerable.Empty<StudentTopicDTO>();
            var topics = allMyTopics.Take(4).ToList();
            var notification =
(await connection.QueryAsync<StudentNotificationDTO>(@"

SELECT

NotificationID,

Title,

Content,

IsRead,

CreatedAt

FROM Notifications

WHERE UserID=@student

ORDER BY CreatedAt DESC

LIMIT 5;

",
new
{
    student = studentId
})).ToList();
            return new StudentDashboardDTO()
            {
                Statistic = statistic,
                RecentPeriods = periods,
                MyTopics = topics,
                Notifications = notification
            };
        }
    
    }
}
