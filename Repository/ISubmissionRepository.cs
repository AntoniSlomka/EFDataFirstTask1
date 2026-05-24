using EFDataFirstTask1.Models;

namespace EFDataFirstTask1.Repository
{
    public interface ISubmissionRepository
    {
        Task AddSubmission(Submission submission);

        Task SaveChanges();

        Task<bool> ExistsSubmissionByAssignemntIdAndStudentId(int studentId, int AssignmentId);

        Task<Submission?> GetSubmissionById(int id);

        void DeleteSubmission(Submission submission);
    }
}
