using EFDataFirstTask1.DTOs;
using EFDataFirstTask1.Repository;

namespace EFDataFirstTask1.Services
{
    public class CourseService : ICourseService
    {

        private readonly ICourseRepository _repository;

        public CourseService(ICourseRepository repository)
        {
            _repository = repository;
        }
        
        public async Task<List<CourseDto>> GetAllIsActiveAsync(bool ActiveOnly)
        {
            var courses = await _repository.GetAllIsActiveAsync(ActiveOnly);

            return courses.Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                Code = c.Code,
                Name = c.Name,
                Credits = c.Credits,
                AssignmentCount = c.Assignments.Count
            }).ToList();
        }

        public async Task<CourseDto> GetByIdAsync(int id)
        {
            var c = await _repository.GetByIdAsync(id);
            if (c == null)
            {
                throw new InvalidOperationException($"Course with id {id} doesn't exist");
            }
            return new CourseDto
            {
                CourseId = c.CourseId,
                Code = c.Code,
                Name = c.Name,
                Credits = c.Credits,
                AssignmentCount = c.Assignments.Count
            };
        }

        public async Task<List<AssignemntDto>> GetCourseAssignemntsById(int id, bool publishedOnly)
        {
            var c = await _repository.GetByIdAsync(id);
            if (c == null)
            {
                throw new InvalidOperationException($"Course with id {id} doesn't exist");
            }
            if (publishedOnly)
            {
                return c.Assignments
                .Where(a => a.IsPublished == true)
                .Select(a => new AssignemntDto
                {
                    AssignmentId = a.AssignmentId,
                    Title = a.Title,
                    DueDate = a.DueDate,
                    MaxPoints = a.MaxPoints,
                    IsPublished = a.IsPublished,
                    SubmissionCount = a.Submissions.Count
                }).ToList();
            }
            return c.Assignments
                .Where(a => a.IsPublished)
                .Select(a => new AssignemntDto
                {
                    AssignmentId = a.AssignmentId,
                    Title = a.Title,
                    DueDate = a.DueDate,
                    MaxPoints = a.MaxPoints,
                    IsPublished = a.IsPublished,
                    SubmissionCount = a.Submissions.Count
                }).ToList();

        }


    }
}
