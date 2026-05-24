using EFDataFirstTask1.DTOs;
using EFDataFirstTask1.Repository;

namespace EFDataFirstTask1.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<StudentDashboardDto> GetStudentDasboardById(int id)
        {
            var student = await _repository.GetStudentById(id);
            if (student == null)
            {
                throw new InvalidOperationException($"Student with id {id} doesn't exist");
            }
            return new StudentDashboardDto
            {
                StudentId = student.StudentId,
                IndexNumber = student.IndexNumber,
                FullName = student.FullName,
                ActiveStatus = student.IsActive,
                EnrollmentsCount = student.Enrollments.Count,
                Submissions = student.Submissions.Select(s => new SubmissionDto
                {
                    SubmissionId = s.SubmissionId,
                    StudentId = s.StudentId,
                    Assignemnt = new AssignemntDto
                    {
                        AssignmentId = s.Assignment.AssignmentId,
                        Title = s.Assignment.Title,
                        DueDate = s.Assignment.DueDate,
                        MaxPoints = s.Assignment.MaxPoints,
                        IsPublished = s.Assignment.IsPublished,
                        SubmissionCount = s.Assignment.SubmissionCount
                    },
                    RepositoryUrl = s.RepositoryUrl,
                    Status = s.Status,
                    Score = s.Score,
                    Feedback = s.Feedback
                }).ToList()
            };
        }
    }
}
