using Microsoft.EntityFrameworkCore;

namespace MyFirstAPI.Data;

public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Movie> Movies { get; set; } // Tạo bảng Movies
}