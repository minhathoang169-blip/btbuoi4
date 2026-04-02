using btbuoi4.Models;
using Microsoft.EntityFrameworkCore;

public class BookDbContext : DbContext
{
    public BookDbContext(DbContextOptions<BookDbContext> options) : base(options) { }

    // PHẢI CÓ ĐỦ 2 DÒNG NÀY THÌ SQL MỚI CHẠY ĐƯỢC
    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories { get; set; }
}