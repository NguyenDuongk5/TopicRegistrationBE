using Dapper;
using TopicRegistration.Repo.Base;
using TopicRegistrationService.DTOs.Period;
using TopicRegistrationService.DTOs.TopicPeriod;
using TopicRegistrationService.IService;


public class PeriodService : IPeriodService
{
    private readonly IDatabaseContext _context;
    private readonly INotificationService _notificationService;

    public PeriodService(
        IDatabaseContext context,
        INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<IEnumerable<PeriodListDTO>> GetPeriods(int userId)
    {
        using var connection = _context.CreateConnection();
        var sql = @"
SELECT
    tp.PeriodID,
    tp.PeriodName,
    tp.Description,
    
    u.FullName AS Owner,
    tp.FacultyID,

    f.FacultyName,

    tp.IsPublic,

    tp.AllowProposal,

    (
        SELECT COUNT(*)
        FROM PeriodMembers pm
        WHERE pm.PeriodID = tp.PeriodID
        AND pm.Status = 'Joined'
    ) AS CurrentMember,

    tp.MaxMember,

    (
        SELECT COUNT(*)
        FROM Topics t
        WHERE t.PeriodID = tp.PeriodID
    ) AS TopicCount,

    tp.StartDate,
    tp.EndDate,
    tp.Status,

    CASE
        WHEN tp.OwnerID = @userId THEN 1
        ELSE 0
    END AS IsOwner,

    CASE
        WHEN EXISTS
        (
            SELECT 1
            FROM PeriodMembers pm
            WHERE pm.PeriodID = tp.PeriodID
            AND pm.UserID = @userId
            AND pm.Status = 'Joined'
        )
        THEN 1
        ELSE 0
    END AS IsJoined

FROM TopicPeriods tp

INNER JOIN Users u
    ON tp.OwnerID = u.UserID

LEFT JOIN Faculties f
    ON tp.FacultyID = f.FacultyID

WHERE
(
    tp.OwnerID = @userId
    OR
    (
      tp.Status <> 'Draft'
      AND
      (
        tp.IsPublic = 1
        OR tp.FacultyID =
    (
        SELECT FacultyID
        FROM Users
        WHERE UserID = @userId
    )
      )
    )
)

ORDER BY tp.CreatedAt DESC;
";
        return await connection.QueryAsync<PeriodListDTO>(sql, new
        {
            userId
        });
    }
    public async Task<int> CreatePeriod(CreatePeriodDTO dto)
    {
        using var connection = _context.CreateConnection();

        if (string.IsNullOrWhiteSpace(dto.PeriodName))
            throw new Exception("Tên đợt đăng ký không được để trống.");

        if (dto.StartDate >= dto.EndDate)
            throw new Exception("Ngày bắt đầu phải nhỏ hơn ngày kết thúc.");

        if (dto.MaxMember < 1)
            throw new Exception("Số thành viên tối đa phải lớn hơn 0.");
        if (dto.IsPublic)
        {
            dto.FacultyID = null;
        }
        else
        {
            dto.FacultyID = await connection.ExecuteScalarAsync<int?>(
                @"SELECT FacultyID
          FROM Users
          WHERE UserID = @OwnerId",
                new { dto.OwnerID });

            if (dto.FacultyID == null)
                throw new Exception("Không tìm thấy khoa của giảng viên.");
        }

        var sql = @"
INSERT INTO TopicPeriods
(
    PeriodName,
    Description,
    FacultyID,
    IsPublic,
    MaxMember,
    OwnerID,
    Status,
    AllowProposal,
    StartDate,
    EndDate,
    CreatedAt,
    UpdatedAt
)
VALUES
(
    @PeriodName,
    @Description,
    @FacultyId,
    @IsPublic,
    @MaxMember,
    @OwnerId,
    'Draft',
    @AllowProposal,
    @StartDate,
    @EndDate,
    NOW(),
    NOW()
);

SELECT LAST_INSERT_ID();
";

        var periodId = await connection.ExecuteScalarAsync<int>(sql, dto);

        var memberSql = @"
INSERT INTO PeriodMembers
(
    PeriodID,
    UserID,
    MemberRole,
    Status,
    JoinDate
)
VALUES
(
    @PeriodID,
    @UserID,
    'Owner',
    'Joined',
    NOW()
);
";

        await connection.ExecuteAsync(memberSql, new
        {
            PeriodID = periodId,
            UserID = dto.OwnerID
        });

        await _notificationService.CreateNotification(
            dto.OwnerID,
            "Đã tạo đợt đăng ký",
            $"Đợt đăng ký \"{dto.PeriodName}\" đã được tạo ở trạng thái chưa công khai.");

        return periodId;
    }

    public async Task PublishPeriod(int periodId, int ownerId)
    {
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(@"
UPDATE TopicPeriods
SET Status = 'Open', UpdatedAt = NOW()
WHERE PeriodID = @periodId
  AND OwnerID = @ownerId
  AND Status = 'Draft';", new { periodId, ownerId });

        if (affected == 0)
            throw new Exception("Chỉ Owner mới được công khai đợt đăng ký đang ở trạng thái nháp.");

        var periodName = await connection.ExecuteScalarAsync<string>(
            "SELECT PeriodName FROM TopicPeriods WHERE PeriodID = @periodId",
            new { periodId });
        await _notificationService.CreateNotification(
            ownerId,
            "Đã công khai đợt đăng ký",
            $"Đợt đăng ký \"{periodName}\" đã được công khai.");
    }

    public async Task DeleteDraftPeriod(int periodId, int ownerId)
    {
        using var connection = _context.CreateConnection();
        connection.Open();
        var isDraftOwner = await connection.ExecuteScalarAsync<bool>(@"
SELECT EXISTS(
  SELECT 1 FROM TopicPeriods
  WHERE PeriodID = @periodId
    AND OwnerID = @ownerId
    AND Status = 'Draft'
);", new { periodId, ownerId });
        if (!isDraftOwner)
            throw new Exception("Chỉ Owner mới được xóa đợt đăng ký chưa công khai.");

        using var transaction = connection.BeginTransaction();
        await connection.ExecuteAsync(
            "DELETE FROM PeriodMembers WHERE PeriodID = @periodId",
            new { periodId }, transaction);
        await connection.ExecuteAsync(
            "DELETE FROM TopicPeriods WHERE PeriodID = @periodId",
            new { periodId }, transaction);
        transaction.Commit();

        await _notificationService.CreateNotification(
            ownerId,
            "Đã xóa đợt đăng ký",
            "Đợt đăng ký chưa công khai đã được xóa.");
    }


}
