using EFDataFirstTask1.Models;

namespace EFDataFirstTask1.Repository
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllIsActiveAsync(bool ActiveOnly);

        Task<Course?> GetByIdAsync(int id);
    }
}
