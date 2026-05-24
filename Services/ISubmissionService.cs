using EFDataFirstTask1.DTOs;

namespace EFDataFirstTask1.Services
{
    public interface ISubmissionService
    {
        Task CreateSubmission(CreateSubmissionDto request);

        Task GradeSubmission(int idSubmission, GradeSubmissionDto request);

        Task DeleteSubmission(int id);
    }
}
