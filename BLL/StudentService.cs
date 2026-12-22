using DAL.Models;

namespace BLL
{
    public class StudentService
    {
        private readonly StudentRepository repo;
        public StudentService(StudentRepository repo) => this.repo = repo;

        public Task<List<Student>> LayDanhSachAsync() => repo.GetAllAsync();
        public Task<bool> ThemAsync(Student s) => repo.AddAsync(s);
        public Task<bool> SuaAsync(Student s) => repo.UpdateAsync(s);
        public Task<bool> XoaAsync(string id) => repo.DeleteAsync(id);
    }
}