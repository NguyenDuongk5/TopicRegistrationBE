-- MySQL 8.x
-- Sao lưu database trước khi chạy.
-- Migration giữ lại TopicMembers và Topics.MaxMember để client cũ còn có thể đọc
-- trong giai đoạn chuyển đổi. Sau khi frontend đã chuyển hoàn toàn mới xóa chúng.

START TRANSACTION;

SET @has_max_group =
(
    SELECT COUNT(*)
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'Topics'
      AND COLUMN_NAME = 'MaxGroup'
);
SET @add_max_group_sql = IF(
    @has_max_group = 0,
    'ALTER TABLE Topics ADD COLUMN MaxGroup INT NOT NULL DEFAULT 3 AFTER MaxMember',
    'SELECT 1'
);
PREPARE add_max_group_stmt FROM @add_max_group_sql;
EXECUTE add_max_group_stmt;
DEALLOCATE PREPARE add_max_group_stmt;

CREATE TABLE IF NOT EXISTS TopicGroups
(
    GroupID INT NOT NULL AUTO_INCREMENT,
    TopicID INT NOT NULL,
    GroupName VARCHAR(200) NOT NULL,
    Status VARCHAR(30) NOT NULL DEFAULT 'Active',
    MaxMember INT NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NULL,
    PRIMARY KEY (GroupID),
    INDEX IX_TopicGroups_TopicID (TopicID),
    CONSTRAINT FK_TopicGroups_Topics
        FOREIGN KEY (TopicID) REFERENCES Topics(TopicID)
        ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS GroupMembers
(
    GroupMemberID INT NOT NULL AUTO_INCREMENT,
    GroupID INT NOT NULL,
    UserID INT NOT NULL,
    Role VARCHAR(20) NOT NULL DEFAULT 'Member',
    Status VARCHAR(30) NOT NULL DEFAULT 'Pending',
    JoinedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ApprovedAt DATETIME NULL,
    LeftAt DATETIME NULL,
    ActiveLeaderGroupID INT GENERATED ALWAYS AS
    (
        CASE
            WHEN Role = 'Leader' AND Status = 'Approved' THEN GroupID
            ELSE NULL
        END
    ) STORED,
    PRIMARY KEY (GroupMemberID),
    INDEX IX_GroupMembers_GroupID_Status (GroupID, Status),
    UNIQUE INDEX UX_GroupMembers_OneLeader (ActiveLeaderGroupID),
    UNIQUE INDEX UX_GroupMembers_Group_User (GroupID, UserID),
    CONSTRAINT FK_GroupMembers_Groups
        FOREIGN KEY (GroupID) REFERENCES TopicGroups(GroupID)
        ON DELETE CASCADE,
    CONSTRAINT FK_GroupMembers_Users
        FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- Mỗi đề tài cũ được chuyển thành một nhóm đầu tiên.
INSERT INTO TopicGroups
    (TopicID, GroupName, Status, MaxMember, CreatedAt, UpdatedAt)
SELECT
    t.TopicID,
    'Nhóm 1',
    CASE
        WHEN t.Status = 'Pending' THEN 'Pending'
        WHEN t.Status IN ('Rejected', 'Completed') THEN t.Status
        ELSE 'Active'
    END,
    t.MaxMember,
    t.CreatedAt,
    t.UpdatedAt
FROM Topics t
WHERE NOT EXISTS
(
    SELECT 1
    FROM TopicGroups g
    WHERE g.TopicID = t.TopicID
);

-- Chuyển toàn bộ lịch sử thành viên cũ sang nhóm đầu tiên của đề tài.
INSERT INTO GroupMembers
    (GroupID, UserID, Role, Status, JoinedAt, ApprovedAt, LeftAt)
SELECT
    g.GroupID,
    tm.UserID,
    tm.Role,
    tm.Status,
    tm.JoinDate,
    tm.ApprovedDate,
    tm.LeftDate
FROM TopicMembers tm
INNER JOIN TopicGroups g
    ON g.TopicID = tm.TopicID
   AND g.GroupID =
   (
       SELECT MIN(g2.GroupID)
       FROM TopicGroups g2
       WHERE g2.TopicID = tm.TopicID
   )
WHERE NOT EXISTS
(
    SELECT 1
    FROM GroupMembers gm
    WHERE gm.GroupID = g.GroupID
      AND gm.UserID = tm.UserID
      AND gm.Status = tm.Status
);

-- Tài liệu cũ được gắn vào nhóm đầu tiên của đề tài.
SET @has_group_id =
(
    SELECT COUNT(*)
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'Attachments'
      AND COLUMN_NAME = 'GroupID'
);

SET @add_group_id_sql = IF(
    @has_group_id = 0,
    'ALTER TABLE Attachments ADD COLUMN GroupID INT NULL AFTER FileID',
    'SELECT 1'
);
PREPARE add_group_id_stmt FROM @add_group_id_sql;
EXECUTE add_group_id_stmt;
DEALLOCATE PREPARE add_group_id_stmt;

UPDATE Attachments a
INNER JOIN TopicGroups g
    ON g.TopicID = a.TopicID
   AND g.GroupID =
   (
       SELECT MIN(g2.GroupID)
       FROM TopicGroups g2
       WHERE g2.TopicID = a.TopicID
   )
SET a.GroupID = g.GroupID
WHERE a.GroupID IS NULL;

-- Cho phép API mới chỉ ghi GroupID trong giai đoạn chuyển đổi.
ALTER TABLE Attachments MODIFY TopicID INT NULL;

COMMIT;

-- Chạy các lệnh dưới đây sau khi xác nhận mọi Attachments đều có GroupID:
-- ALTER TABLE Attachments MODIFY GroupID INT NOT NULL;
-- ALTER TABLE Attachments
--   ADD CONSTRAINT FK_Attachments_TopicGroups
--   FOREIGN KEY (GroupID) REFERENCES TopicGroups(GroupID) ON DELETE CASCADE;
-- ALTER TABLE Attachments DROP FOREIGN KEY <ten_fk_topic_hien_tai>;
-- ALTER TABLE Attachments DROP COLUMN TopicID;
