namespace TopicRegistrationAPI.DTOs
{
    public class AdminFilterParams
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 5;
        public string? Search { get; set; } = "";
        public string? Status { get; set; } = "All"; // Dùng chung cho cả Role hoặc Status tab
    }

    // Object bọc kết quả trả về kèm thông tin phân trang
    public class PaginationResult<T>
    {
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public List<T> Data { get; set; } = new List<T>();
    }
}