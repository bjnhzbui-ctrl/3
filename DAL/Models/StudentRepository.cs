using Microsoft.EntityFrameworkCore;

namespace DAL.Models
{
    public class StudentRepository
    {
        public async Task<List<Student>> GetAllAsync()
        {
            using var db = new QLSVDbContext();
            return await db.Students.ToListAsync();
        }

        public async Task<bool> AddAsync(Student s)
        {
            using var db = new QLSVDbContext();
            if (await db.Students.FindAsync(s.StudentId) != null) return false;
            db.Students.Add(s);
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(Student s)
        {
            using var db = new QLSVDbContext();
            var cu = await db.Students.FindAsync(s.StudentId);
            if (cu == null) return false;
            db.Entry(cu).CurrentValues.SetValues(s);
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            using var db = new QLSVDbContext();
            var s = await db.Students.FindAsync(id);
            if (s == null) return false;
            db.Students.Remove(s);
            await db.SaveChangesAsync();
            return true;
        }
    }
}