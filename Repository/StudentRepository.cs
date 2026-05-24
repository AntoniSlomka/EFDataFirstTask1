using EFDataFirstTask1.Data;
using EFDataFirstTask1.Models;
using Microsoft.EntityFrameworkCore;

namespace EFDataFirstTask1.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly UniversityTasksDbContext _context;

        public StudentRepository(UniversityTasksDbContext context)
        {
            _context = context;
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await _context.Students
                .AsNoTracking()
                .Include(s => s.Submissions)
                    .ThenInclude(sub => sub.Assignment)
                .Include(s => s.Enrollments)
                .Where(s => s.StudentId == id)
                .FirstOrDefaultAsync();
        }
        public async Task<bool> ExistsById(int id)
        {
            var assignemnt = await _context.Students.Where(s => s.StudentId == id).FirstOrDefaultAsync();
            return assignemnt != null;
        }

    }
}
