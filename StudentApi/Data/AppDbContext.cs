using Microsoft.EntityFrameworkCore;
using StudentApi.Models;

namespace StudentApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Remove seed data block
            // modelBuilder.Entity<Student>().HasData(
            //     new Student { StudentId = 1, StudentName = "Alice", Class = "10A" },
            //     new Student { StudentId = 2, StudentName = "Bob", Class = "10B" }
            // );

        }


    }
}
