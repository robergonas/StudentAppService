// En StudentApp.Infrastructure.Persistence
using Microsoft.EntityFrameworkCore;
using StudentApp.Domain.Entities;

namespace StudentApp.Infrastructure.Persistence;
public class StudentAppContext : DbContext
{
    public StudentAppContext(DbContextOptions<StudentAppContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuración de la PK compuesta para UserRole[cite: 7]
        modelBuilder.Entity<UserRole>().HasKey(ur => new { ur.UserId, ur.RoleId });
    }
}