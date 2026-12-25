using ExamLookupWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamLookupWeb.Data;

/// <summary>
/// DbContext quản lý kết nối cơ sở dữ liệu SQLite
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<StudentExamRecord> StudentExamRecords => Set<StudentExamRecord>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StudentExamRecord>()
            .HasIndex(x => new { x.StudentCode, x.ExamType });

        modelBuilder.Entity<AdminUser>()
            .HasIndex(x => x.Email)
            .IsUnique();
    }
}
