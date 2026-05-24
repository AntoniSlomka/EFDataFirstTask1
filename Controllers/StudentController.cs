using EFDataFirstTask1.DTOs;
using EFDataFirstTask1.Services;
using Microsoft.AspNetCore.Mvc;

namespace EFDataFirstTask1.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentController : ControllerBase
    {

        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        [Route("{idStudent}/dashboard")]
        public async Task<ActionResult<StudentDashboardDto>> GetStudentDashboardById(int idStudent)
        {
            try
            {
                return Ok(await _studentService.GetStudentDasboardById(idStudent));
            }
            catch (InvalidOperationException e)
            {
                return NotFound(e.Message);                
            }
        }

    }
}
