using EFDataFirstTask1.Models;

namespace EFDataFirstTask1.Repository
{
    public interface IAssignmentRepository
    {
        Task<bool> ExistsById(int id);

        Task<Assignment?> GetAssignmentById(int id);
    }
}
