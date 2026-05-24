using EFDataFirstTask1.DTOs;

namespace EFDataFirstTask1.Services
{
    public interface IStudentService
    {
        Task<StudentDashboardDto> GetStudentDasboardById(int id);
    }
}
