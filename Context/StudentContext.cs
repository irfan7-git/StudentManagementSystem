using Microsoft.EntityFrameworkCore;
using SchoolStudentInfo.Models;

namespace SchoolStudentInfo.Context
{
    public class StudentContext : DbContext
    {
        public StudentContext(DbContextOptions<StudentContext> options)
            : base(options)
        {
        }

        public DbSet<Student> StudentHeader { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().ToTable("StudentHeader");
        }
    }
}