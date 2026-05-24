using EFDataFirstTask1.Data;
using EFDataFirstTask1.Models;
using Microsoft.EntityFrameworkCore;

namespace EFDataFirstTask1.Repository
{
    public class AssignmentRepository : IAssignmentRepository
    {
        private readonly UniversityTasksDbContext _context;

        public AssignmentRepository(UniversityTasksDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsById(int id)
        {
            var assignemnt = await _context.Assignments.Where(a => a.AssignmentId == id).FirstOrDefaultAsync();
            return assignemnt != null;
        }

        public async Task<Assignment?> GetAssignmentById(int id)
        {
            return await _context.Assignments
                .AsNoTracking()
                .Where(a => a.AssignmentId == id)
                .Include(a => a.Submissions)
                .FirstOrDefaultAsync();
        }
    }
}
