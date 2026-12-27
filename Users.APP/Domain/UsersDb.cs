using Microsoft.EntityFrameworkCore;
namespace Users.APP.Domain
{
 public class UsersDb : DbContext
 {
  public DbSet<User> Users { get; set; }
  public DbSet<Role> Roles { get; set; }
  public DbSet<Status> Statuses { get; set; }
  public DbSet<UserRole> UserRoles { get; set; }
  public UsersDb(DbContextOptions<UsersDb> options) : base(options) { }
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Role>().HasData(
      new { Id = 1, Name = "Admin" },
      new { Id = 2, Name = "User" });
    modelBuilder.Entity<Status>().HasData(
      new { Id = 1, Name = "Active" },
      new { Id = 2, Name = "Inactive" });
  }
 }
}
