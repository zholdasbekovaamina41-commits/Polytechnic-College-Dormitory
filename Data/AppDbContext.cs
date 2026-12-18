using CollegeDormitory.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegeDormitory.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Accommodation> Accommodations => Set<Accommodation>();
    public DbSet<CollegeDormitory.Models.Application> Applications { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=CollegeDormitoryDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Application>()
            .HasOne(a => a.Student).WithMany(s => s.Applications)
            .HasForeignKey(a => a.StudentID).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Accommodation>()
            .HasOne(a => a.Student).WithMany()
            .HasForeignKey(a => a.StudentID).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Accommodation>()
            .HasOne(a => a.Room).WithMany()
            .HasForeignKey(a => a.RoomID).OnDelete(DeleteBehavior.Restrict);
    }
}
