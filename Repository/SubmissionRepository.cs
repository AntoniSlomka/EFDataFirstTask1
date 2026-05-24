using EFDataFirstTask1.Data;
using EFDataFirstTask1.Models;
using Microsoft.EntityFrameworkCore;

namespace EFDataFirstTask1.Repository
{
    public class SubmissionRepository : ISubmissionRepository
    {

        private readonly UniversityTasksDbContext _context;

        public SubmissionRepository(UniversityTasksDbContext context)
        {
            _context = context;
        }

        public async Task AddSubmission(Submission submission)
        {
            await _context.Submissions.AddAsync(submission);
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsSubmissionByAssignemntIdAndStudentId(int studentId, int AssignmentId)
        {
            return await _context.Submissions.Where(s => s.StudentId == studentId && s.AssignmentId == AssignmentId).FirstOrDefaultAsync() != null;
        }

        public async Task<Submission?> GetSubmissionById(int id)
        {
            return await _context.Submissions
                .Where(s => s.SubmissionId == id)
                .Include(s => s.Assignment)
                .FirstOrDefaultAsync();
        }

        public void DeleteSubmission(Submission submission)
        {
            _context.Submissions.Remove(submission);
        }

    }
}
