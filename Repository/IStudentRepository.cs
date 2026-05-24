using EFDataFirstTask1.Models;

namespace EFDataFirstTask1.Repository
{
    public interface IStudentRepository
    {
        Task<Student?> GetStudentById(int id);

        Task<bool> ExistsById(int id);
    }
}
