using EFDataFirstTask1.DTOs;
using EFDataFirstTask1.Models;
using EFDataFirstTask1.Repository;
using Microsoft.IdentityModel.Tokens;

namespace EFDataFirstTask1.Services
{
    public class SubmissionService : ISubmissionService
    {
        private readonly ISubmissionRepository _submissionRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IAssignmentRepository _assignmentRepository;

        public SubmissionService(ISubmissionRepository repository, IStudentRepository studentRepository, IAssignmentRepository assignmentRepository)
        {
            _submissionRepository = repository;
            _studentRepository = studentRepository;
            _assignmentRepository = assignmentRepository;
        }

        public async Task CreateSubmission(CreateSubmissionDto request)
        {
            var student = await _studentRepository.GetStudentById(request.StudentId);
            if (student == null)
                throw new InvalidOperationException($"Student with id {request.StudentId} doesn't exist");

            var assignment = await _assignmentRepository.GetAssignmentById(request.AssignmentId);
            if (assignment == null)
                throw new InvalidOperationException($"Assignment with id {request.AssignmentId} doesn't exist");

            if (student!.IsActive == false)
            {
                throw new InvalidOperationException($"Student with id {request.StudentId} isn't active");
            }

            if (assignment!.IsPublished == false)
            {
                throw new InvalidOperationException($"Assignment with id {request.AssignmentId} isn't published");
            }

            var enroll = student.Enrollments.Where(e => e.CourseId == assignment.CourseId).FirstOrDefault();

            if (enroll == null)
            {
                throw new InvalidOperationException($"Student with id {request.StudentId} isn't enrolled in the course with id {assignment.CourseId}");
            }

            if (enroll.Status != "Active" && enroll.Status != "Completed")
            {
                throw new InvalidOperationException($"Enrollment with id {enroll.EnrollmentId} doesn't have a required status of \"Active\" or \"Completed\"");
            }

            if (await _submissionRepository.ExistsSubmissionByAssignemntIdAndStudentId(student.StudentId, assignment.AssignmentId))
            {
                throw new InvalidOperationException($"Student with id {student.StudentId} already has an existing submission for assignment with id {assignment.AssignmentId}");
            }

            if (request.RepositoryUrl.IsNullOrEmpty())
            {
                throw new InvalidOperationException("Repository URL cannot be null or empty");
            }

            if (!request.RepositoryUrl.StartsWith("https://"))
            {
                throw new InvalidOperationException("Repository URL must start with https://");
            }

            Submission submission = new Submission()
            {
                StudentId = student.StudentId,
                AssignmentId = assignment.AssignmentId,
                RepositoryUrl = request.RepositoryUrl,
                SubmittedAt = DateTime.Now,
                Status = assignment.isOverdue(DateTime.Now) ? "Late" : "Submitted"
            };

            await _submissionRepository.AddSubmission(submission);
            await _submissionRepository.SaveChanges();
        }

        public async Task GradeSubmission(int idSubmission, GradeSubmissionDto request)
        {
            var submission = await _submissionRepository.GetSubmissionById(idSubmission);
            if (submission == null)
            {
                throw new InvalidOperationException($"Submission with id {idSubmission} doesn't exist");
            }

            if (request.Score < 0)
            {
                throw new InvalidOperationException("Score cannot be lower than 0");
            }
            if (request.Score > submission.Assignment.MaxPoints)
            {
                throw new InvalidOperationException("Score cannot exceede the assignments Max Points");
            }

            submission.Score = request.Score;
            submission.Feedback = request.Feedback;
            submission.Status = "Graded";

            await _submissionRepository.SaveChanges();
        }

        public async Task DeleteSubmission(int id)
        {
            var submission = await _submissionRepository.GetSubmissionById(id);
            if (submission == null)
                throw new InvalidOperationException($"Submission with id {id} doesn't exist");

            if (submission.Status == "Graded")
                throw new InvalidDataException($"Cannot delete Submission with status \"Graded\"");

            _submissionRepository.DeleteSubmission(submission);
            await _submissionRepository.SaveChanges();
        }


    }
}
