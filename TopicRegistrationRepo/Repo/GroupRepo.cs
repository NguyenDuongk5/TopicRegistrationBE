using Dapper;
using TopicRegistration.Repo.Base;
using TopicRegistrationRepo.Entity;

namespace TopicRegistrationRepo.Repo
{
    public class GroupRepo : BaseRepo, IGroupRepo
    {
        public GroupRepo(IDatabaseContext context) : base(context) { }

        public async Task<TopicGroup> GetByIdAsync(int groupId)
        {
            const string sql = @"SELECT *
FROM TopicGroups
WHERE GroupID = @groupId;";

            return await Connection.QueryFirstOrDefaultAsync<TopicGroup>(
                sql,
                new { groupId });
        }

        public async Task<IReadOnlyList<TopicGroup>> GetByTopicIdAsync(int topicId)
        {
            const string sql = @"SELECT g.*
FROM TopicGroups g
WHERE g.TopicID = @topicId
ORDER BY g.CreatedAt, g.GroupID;";

            return (await QueryAsync<TopicGroup>(sql, new { topicId })).ToList();
        }

        public async Task<IReadOnlyList<GroupMember>> GetMembersAsync(
            int groupId,
            string? status = null)
        {
            const string sql = @"SELECT gm.*, u.*
FROM GroupMembers gm
INNER JOIN Users u ON u.UserID = gm.UserID
WHERE gm.GroupID = @groupId
  AND (@status IS NULL OR gm.Status = @status)
ORDER BY CASE WHEN gm.Role = 'Leader' THEN 0 ELSE 1 END, gm.JoinedAt;";

            var rows = await Connection.QueryAsync<GroupMember, User, GroupMember>(
                sql,
                (member, user) =>
                {
                    member.User = user;
                    return member;
                },
                new { groupId, status },
                splitOn: "UserID");

            return rows.ToList();
        }

        public async Task<GroupMember> GetMemberByIdAsync(int groupMemberId)
        {
            const string sql = @"SELECT *
FROM GroupMembers
WHERE GroupMemberID = @groupMemberId;";

            return await Connection.QueryFirstOrDefaultAsync<GroupMember>(
                sql,
                new { groupMemberId });
        }

        public async Task<GroupMember> GetActiveMembershipAsync(int userId, int periodId)
        {
            const string sql = @"SELECT gm.*
FROM GroupMembers gm
INNER JOIN TopicGroups g ON g.GroupID = gm.GroupID
INNER JOIN Topics t ON t.TopicID = g.TopicID
WHERE gm.UserID = @userId
  AND t.PeriodID = @periodId
  AND gm.Status IN ('Pending', 'Approved')
ORDER BY gm.GroupMemberID DESC
LIMIT 1;";

            return await Connection.QueryFirstOrDefaultAsync<GroupMember>(
                sql,
                new { userId, periodId });
        }

        public Task<int> CreateGroupAsync(TopicGroup group)
        {
            const string sql = @"INSERT INTO TopicGroups
    (TopicID, GroupName, Status, MaxMember, CreatedAt, UpdatedAt)
VALUES
    (@TopicID, @GroupName, @Status, @MaxMember, @CreatedAt, @UpdatedAt);
SELECT LAST_INSERT_ID();";

            return ExecuteScalarAsync<int>(sql, group);
        }

        public Task<int> AddMemberAsync(GroupMember member)
        {
            const string sql = @"INSERT INTO GroupMembers
    (GroupID, UserID, Role, Status, JoinedAt, ApprovedAt, LeftAt)
VALUES
    (@GroupID, @UserID, @Role, @Status, @JoinedAt, @ApprovedAt, @LeftAt);
SELECT LAST_INSERT_ID();";

            return ExecuteScalarAsync<int>(sql, member);
        }

        public Task UpdateMemberStatusAsync(int groupMemberId, string status)
        {
            const string sql = @"UPDATE GroupMembers
SET Status = @status,
    ApprovedAt = CASE WHEN @status = 'Approved' THEN NOW() ELSE ApprovedAt END,
    LeftAt = CASE WHEN @status = 'Left' THEN NOW() ELSE LeftAt END
WHERE GroupMemberID = @groupMemberId;";

            return ExecuteAsync(sql, new { groupMemberId, status });
        }

        public Task UpdateMemberRoleAsync(int groupMemberId, string role)
        {
            const string sql = @"UPDATE GroupMembers
SET Role = @role
WHERE GroupMemberID = @groupMemberId;";

            return ExecuteAsync(sql, new { groupMemberId, role });
        }

        public Task UpdateGroupStatusAsync(int groupId, string status)
        {
            const string sql = @"UPDATE TopicGroups
SET Status = @status, UpdatedAt = NOW()
WHERE GroupID = @groupId;";

            return ExecuteAsync(sql, new { groupId, status });
        }

        public Task DeleteGroupAsync(int groupId)
        {
            const string sql = @"
DELETE FROM GroupMembers WHERE GroupID = @groupId;
DELETE FROM TopicGroups WHERE GroupID = @groupId;";
            return ExecuteAsync(sql, new { groupId });
        }

        public Task<int> CountGroupsAsync()
        {
            return ExecuteScalarAsync<int>("SELECT COUNT(*) FROM TopicGroups");
        }

        public Task<int> CountGroupsByStatusAsync(string status)
        {
            return ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM TopicGroups WHERE Status = @status",
                new { status });
        }
    }
}
