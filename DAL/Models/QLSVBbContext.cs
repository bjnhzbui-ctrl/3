using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class QLSVDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder o)
            => o.UseSqlServer(@"Server=BUIBINH\SQLEXPRESS;Database=QLSV;Trusted_Connection=True;TrustServerCertificate=True");

        protected override void OnModelCreating(ModelBuilder b)
            => b.Entity<Student>().HasData(new Student
            {
                StudentId = "SV01",
                FullName = "Nguyen Van A",
                Gender = "Nam",
                Faculty = "CNTT",
                DateOfBirth = new DateTime(2005, 1, 1),
                AverageScore = 8
            });
    }
}