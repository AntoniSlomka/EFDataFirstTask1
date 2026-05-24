using EFDataFirstTask1.DTOs;
using EFDataFirstTask1.Services;
using Microsoft.AspNetCore.Mvc;

namespace EFDataFirstTask1.Controllers
{
    [ApiController]
    [Route("api/courses")]
    public class CourseController : ControllerBase
    {

        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }


        [HttpGet]
        public async Task<ActionResult<List<CourseDto>>> GetAllIsActiveCourses(bool activeOnly)
        {
            return Ok(await _courseService.GetAllIsActiveAsync(activeOnly));
        } 

    }
}
