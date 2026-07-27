using System.Threading.Tasks;
using TopicRegistration.Repo.Base;
using TopicRegistrationRepo.Entity;
using Dapper;

namespace TopicRegistrationRepo.Repo
{
    public class UserRepo : BaseRepo, IUserRepo
    {
        public UserRepo(IDatabaseContext context) : base(context)
        {
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            const string sql = "SELECT * FROM Users WHERE Username = @username";
            return await QueryFirstAsync<User>(sql, new { username });
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            const string sql = "SELECT * FROM Users WHERE Email = @email";
            return await QueryFirstAsync<User>(sql, new { email });
        }
        public async Task<User> GetByUsernameOrEmailAsync(string account)
        {
            const string sql = @"
        SELECT *
        FROM Users
        WHERE Username = @account
           OR Email = @account
        LIMIT 1";

            return await QueryFirstAsync<User>(sql, new { account });
        }
        public async Task<User> GetByIdAsync(int id)
        {
            const string sql = @"
        SELECT 
            u.UserID,
            u.FacultyID,
            u.Username,
            u.Password,
            u.FullName,
            u.Email,
            u.Phone,
            u.Avatar,
            u.Role,
            u.Status,
            u.CreatedAt,
            u.UpdatedAt,
            f.FacultyName AS FacultyName
        FROM Users u
        LEFT JOIN Faculties f 
            ON u.FacultyID = f.FacultyID
        WHERE u.UserID = @id";

            return await QueryFirstAsync<User>(sql, new { id });
        }
        public async Task UpdateAsync(User user)
        {
            const string sql = @"UPDATE Users SET 
                FullName = @FullName,
                Email = @Email,
                Phone = @Phone,
                Avatar = @Avatar,
                Status = @Status,
                UpdatedAt = @UpdatedAt
                WHERE UserID = @UserID";
            
            await ExecuteAsync(sql, user);
        }
        public async Task ChangePasswordAsync(
    int userId,
    string password
)
        {
            const string sql = @"
        UPDATE Users
        SET Password = @Password,
            UpdatedAt = NOW()
        WHERE UserID = @UserID";

            await ExecuteAsync(sql, new
            {
                UserID = userId,
                Password = password
            });
        }
    }
}
