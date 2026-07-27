using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopicRegistrationAPI.DTOs;
using TopicRegistrationRepo.Data;
using TopicRegistrationRepo.Entity;
using TopicRegistrationService.DTOs.Admin;
using TopicRegistrationService.DTOs.Faculty;
using TopicRegistrationService.IService;

namespace TopicRegistrationService.Service
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;

        public AdminService(ApplicationDbContext context)
        {
            _context = context;
        }
        // Tạo tài khoản người dùng mới (Giảng viên, Sinh viên)
        public async Task<string> CreateUserAsync(User user)
        {
            var usernameExist = await _context.Users
                .AnyAsync(x => x.Username == user.Username);

            if (usernameExist)
                return "Tên tài khoản đã tồn tại.";

            var emailExist = await _context.Users
                .AnyAsync(x => x.Email == user.Email);

            if (emailExist)
                return "Email đã được sử dụng.";

            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            user.Status = "Active";
            user.CreatedAt = DateTime.Now;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return "Thành công";
        }
        // Xem thống kê hệ thống
        public async Task<object> GetSystemStatsAsync()
        {
            int totalStudents = await _context.Users.CountAsync(u => u.Role == "Student");
            int totalLecturers = await _context.Users.CountAsync(u => u.Role == "Lecturer");
            int totalActiveTopics = await _context.Topics.CountAsync(u => u.Status == "InProgress");
            int totalPeriods = await _context.TopicPeriods.CountAsync();
            int totalFinishedTopics = await _context.Topics.CountAsync(u => u.Status == "Finished" || u.Status == "Completed");
            int totalPendingTopics = await _context.Topics.CountAsync(u => u.Status == "Pending");

            return new
            {
                Students = totalStudents,
                Lecturers = totalLecturers,
                ActiveTopics = totalActiveTopics,
                Periods = totalPeriods,
                FinishedTopics = totalFinishedTopics,
                PendingTopics = totalPendingTopics
            };
        }

        // 1. XỬ LÝ LỌC & PHÂN TRANG NGƯỜI DÙNG (UsersTab)
        //public async Task<PaginationResult<User>> GetUsersAsync(AdminFilterParams filterParams)
        //{
        //    var query = _context.Users.AsQueryable();

        //    if (!string.IsNullOrEmpty(filterParams.Search))
        //    {
        //        var search = filterParams.Search.ToLower();
        //        query = query.Where(u => u.FullName.ToLower().Contains(search)
        //                              || u.Username.ToLower().Contains(search)
        //                              || u.Email.ToLower().Contains(search));
        //    }

        //    if (!string.IsNullOrEmpty(filterParams.Status) && filterParams.Status != "All")
        //    {
        //        query = query.Where(u => u.Role == filterParams.Status);
        //    }

        //    var totalItems = await query.CountAsync();

        //    var data = await query.Skip((filterParams.Page - 1) * filterParams.Size)
        //                          .Take(filterParams.Size)
        //                          .ToListAsync();

        //    return new PaginationResult<User>
        //    {
        //        TotalItems = totalItems,
        //        TotalPages = (int)Math.Ceiling((double)totalItems / filterParams.Size),
        //        CurrentPage = filterParams.Page,
        //        Data = data
        //    };
        //}

        // 2. XỬ LÝ LỌC & PHÂN TRANG ĐỢT ĐĂNG KÝ (PeriodsTab)
        public async Task<PaginationResult<User>> GetUsersAsync(AdminFilterParams filterParams)
        {
            var query =
                from u in _context.Users
                join f in _context.Faculties
                on u.FacultyID equals f.FacultyID into uf
                from f in uf.DefaultIfEmpty()
                select new User
                {
                    UserID = u.UserID,
                    FacultyID = u.FacultyID,
                    Username = u.Username,
                    Password = u.Password,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone ?? "",
                    Avatar = u.Avatar ?? "",
                    Role = u.Role,
                    Status = u.Status,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt,
                    FacultyName = f != null ? f.FacultyName : ""
                };


            if (!string.IsNullOrEmpty(filterParams.Search))
            {
                var search = filterParams.Search.ToLower();

                query = query.Where(u =>
                    u.FullName.ToLower().Contains(search)
                    || u.Username.ToLower().Contains(search)
                    || u.Email.ToLower().Contains(search));
            }


            if (!string.IsNullOrEmpty(filterParams.Status)
                && filterParams.Status != "All")
            {
                query = query.Where(u => u.Role == filterParams.Status);
            }


            var totalItems = await query.CountAsync();


            var data = await query
                .Skip((filterParams.Page - 1) * filterParams.Size)
                .Take(filterParams.Size)
                .ToListAsync();

            foreach (var user in data)
            {
                user.IsOnline = UserPresenceTracker.IsOnline(user.UserID);
                user.LastSeenAt = UserPresenceTracker.GetLastSeen(user.UserID);
            }

            return new PaginationResult<User>
            {
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(
                    (double)totalItems / filterParams.Size),
                CurrentPage = filterParams.Page,
                Data = data
            };
        }
        public async Task<PaginationResult<TopicPeriod>> GetPeriodsAsync(AdminFilterParams filterParams)
        {
            var now = DateTime.Now;
            var expiredPeriods = await _context.TopicPeriods
                .Where(p =>
                    (p.Status == "Open" || p.Status == "Locked")
                    && p.EndDate <= now)
                .ToListAsync();
            foreach (var period in expiredPeriods)
            {
                period.Status = "Closed";
                period.UpdatedAt = now;
            }
            if (expiredPeriods.Count > 0)
                await _context.SaveChangesAsync();

            var query = _context.TopicPeriods.AsQueryable();

            if (!string.IsNullOrEmpty(filterParams.Search))
            {
                var search = filterParams.Search.ToLower();
                query = query.Where(p => p.PeriodName.ToLower().Contains(search));
            }

            if (!string.IsNullOrEmpty(filterParams.Status) && filterParams.Status != "All")
            {
                query = query.Where(p => p.Status == filterParams.Status);
            }

            var totalItems = await query.CountAsync();

            var data = await query.Skip((filterParams.Page - 1) * filterParams.Size)
                                  .Take(filterParams.Size)
                                  .ToListAsync();

            var facultyIds = data
                .Where(p => p.FacultyID.HasValue)
                .Select(p => p.FacultyID!.Value)
                .Distinct()
                .ToList();
            var facultyNames = await _context.Faculties
                .Where(f => facultyIds.Contains(f.FacultyID))
                .ToDictionaryAsync(f => f.FacultyID, f => f.FacultyName);
            foreach (var period in data)
            {
                period.FacultyName =
                    period.FacultyID.HasValue
                    && facultyNames.TryGetValue(
                        period.FacultyID.Value,
                        out var facultyName)
                        ? facultyName
                        : "";
            }

            return new PaginationResult<TopicPeriod>
            {
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double)totalItems / filterParams.Size),
                CurrentPage = filterParams.Page,
                Data = data
            };
        }

        public async Task<string> ClosePeriodAsync(int periodId)
        {
            var period = await _context.TopicPeriods.FindAsync(periodId);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại.");
            if (period.Status == "Draft")
                throw new Exception("Không thể đóng đợt đăng ký chưa công khai.");
            if (period.Status == "Closed")
                return "Đợt đăng ký đã ở trạng thái đóng.";

            period.Status = "Closed";
            period.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return "Đã đóng đợt đăng ký.";
        }

        public async Task<string> OpenPeriodAsync(int periodId)
        {
            var period = await _context.TopicPeriods.FindAsync(periodId);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại.");
            if (period.Status != "Closed")
                throw new Exception("Chỉ có thể mở lại đợt đăng ký đang đóng.");
            if (period.EndDate <= DateTime.Now)
                throw new Exception("Không thể mở lại đợt đăng ký đã hết hạn.");

            period.Status = "Open";
            period.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return "Đã mở lại đợt đăng ký.";
        }

        // 3. XỬ LÝ LỌC & PHÂN TRANG ĐỀ TÀI (TopicsTab)
        public async Task<PaginationResult<object>> GetTopicsAsync(AdminFilterParams filterParams)
        {
            // Sử dụng Join trực tiếp thay vì .Include tự động để tránh lỗi cấu trúc Navigation Property chưa đồng bộ
            var query = from t in _context.Topics
                        join p in _context.TopicPeriods on t.PeriodID equals p.PeriodID into tp
                        from p in tp.DefaultIfEmpty()
                        join u in _context.Users on t.SupervisorID equals u.UserID into tu
                        from u in tu.DefaultIfEmpty()
                        select new
                        {
                            TopicID = t.TopicID,
                            Title = t.Title,
                            Status = t.Status,
                            PeriodName = p != null ? p.PeriodName : "",
                            SupervisorName = u != null ? u.FullName : "Chưa phân công (Chờ duyệt)"
                        };

            if (!string.IsNullOrEmpty(filterParams.Search))
            {
                var search = filterParams.Search.ToLower();
                query = query.Where(t => t.Title.ToLower().Contains(search)
                                      || t.PeriodName.ToLower().Contains(search));
            }

            if (!string.IsNullOrEmpty(filterParams.Status) && filterParams.Status != "All")
            {
                query = query.Where(t => t.Status == filterParams.Status);
            }

            var totalItems = await query.CountAsync();

            // Thực hiện Phân trang và bốc dữ liệu ra bộ nhớ RAM
            var rawData = await query.Skip((filterParams.Page - 1) * filterParams.Size)
                                     .Take(filterParams.Size)
                                     .ToListAsync();

            // Cast danh sách匿名 sang List<object> hợp lệ để trả về DTO phân trang cho Controller công khai
            var dataList = rawData.Cast<object>().ToList();

            return new PaginationResult<object>
            {
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double)totalItems / filterParams.Size),
                CurrentPage = filterParams.Page,
                Data = dataList
            };
        }
        public async Task<object> GetTopicDetailsAsync(int id)
        {
            // 1. Dùng LINQ Join thủ công lấy thông tin Đề tài, Đợt đăng ký và Giảng viên hướng dẫn
            var topicQuery = from t in _context.Topics
                             join p in _context.TopicPeriods on t.PeriodID equals p.PeriodID into tp
                             from p in tp.DefaultIfEmpty()
                             join u in _context.Users on t.SupervisorID equals u.UserID into tu
                             from u in tu.DefaultIfEmpty()
                             where t.TopicID == id
                             select new
                             {
                                 TopicID = t.TopicID,
                                 Title = t.Title,
                                 Description = t.Description,
                                 Status = t.Status,
                                 PeriodName = p != null ? p.PeriodName : "",
                                 SupervisorName = u != null ? u.FullName : "Chưa phân công (Chờ duyệt)"
                             };

            var topicData = await topicQuery.FirstOrDefaultAsync();

            // Nếu không tìm thấy đề tài tương ứng với ID truyền lên từ Front-end thì trả về null (Controller sẽ sinh lỗi 404)
            if (topicData == null) return null;

            // 2. Lấy danh sách thành viên nhóm đang thực hiện đề tài từ bảng thực tế TopicMembers
            // Thực hiện Join qua bảng Users để lấy chi tiết mã sinh viên và họ tên hiển thị lên Popup
            var members = await (from tm in _context.TopicMembers
                                 join u in _context.Users on tm.UserID equals u.UserID
                                 where tm.TopicID == id && (tm.Status == "Approved" || tm.Status == "Pending") // Lọc các sinh viên đang trong nhóm hoặc chờ duyệt
                                 select new
                                 {
                                     studentID = u.Username, // Mã sinh viên chính là Username trong hệ thống của bạn
                                     fullName = u.FullName,   // Họ tên sinh viên
                                     isLeader = tm.Role == "Leader" // Kiểm tra vai trò dựa trên chuỗi 'Leader' trong cột Role
                                 }).ToListAsync();

            // 3. Trả về đối tượng ẩn danh bọc cấu trúc JSON tương thích tuyệt đối với Front-end Vue
            return new
            {
                topicID = topicData.TopicID,
                title = topicData.Title,
                description = topicData.Description,
                status = topicData.Status,
                periodName = topicData.PeriodName,
                supervisorName = topicData.SupervisorName,
                members = members
            };
        }

        public async Task<List<FacultyDTO>> GetFacultiesAsync()
        {
            return await _context.Faculties
                .OrderBy(f => f.FacultyID)
                .Select(f => new FacultyDTO
                {
                    FacultyID = f.FacultyID,
                    FacultyName = f.FacultyName
                })
                .ToListAsync();
        }
    }
}
