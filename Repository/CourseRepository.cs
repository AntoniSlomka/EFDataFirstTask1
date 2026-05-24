using EFDataFirstTask1.Data;
using EFDataFirstTask1.Models;
using Microsoft.EntityFrameworkCore;

namespace EFDataFirstTask1.Repository
{
    public class CourseRepository : ICourseRepository
    {

        private readonly UniversityTasksDbContext _context;

        public CourseRepository(UniversityTasksDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAllIsActiveAsync(bool ActiveOnly)
        {
            if (ActiveOnly)
            {
                return await _context.Courses
                .AsNoTracking()
                .Include(c => c.Assignments)
                .Where(c => c.IsActive == true)
                .ToListAsync();
            } else
            {
                return await _context.Courses
                .AsNoTracking()
                .Include(c => c.Assignments)
                .ToListAsync();
            }
            
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses
                .AsNoTracking()
                .Include(c => c.Assignments)
                .Where(c => c.CourseId == id)
                .FirstOrDefaultAsync();
        }
    }
}
