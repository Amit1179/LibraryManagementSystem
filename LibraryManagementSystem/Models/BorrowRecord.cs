namespace LibraryManagementSystem.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
    }
}
