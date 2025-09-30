using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }
        public DbSet<Models.Book> Books => Set<Book>();
        public DbSet<Models.BorrowRecord> BorrowRecords => Set<BorrowRecord>();
        
    }
}
