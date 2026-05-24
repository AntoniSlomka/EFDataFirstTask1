using EFDataFirstTask1.DTOs;

namespace EFDataFirstTask1.Services
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetAllIsActiveAsync(bool ActiveOnly);

        Task<CourseDto> GetByIdAsync(int id);

        Task<List<AssignemntDto>> GetCourseAssignemntsById(int id, bool publishedOnly);

    }
}
