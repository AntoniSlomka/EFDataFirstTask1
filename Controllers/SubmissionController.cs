using EFDataFirstTask1.DTOs;
using EFDataFirstTask1.Services;
using Microsoft.AspNetCore.Mvc;

namespace EFDataFirstTask1.Controllers
{
    [ApiController]
    [Route("api/submissions")]
    public class SubmissionController : ControllerBase
    {

        private readonly ISubmissionService _submissionService;

        public SubmissionController(ISubmissionService submissionService)
        {
            _submissionService = submissionService;
        }

        [HttpPost]
        public async Task<ActionResult> CreateNewSubmission(CreateSubmissionDto request)
        {
            try
            {
                await _submissionService.CreateSubmission(request);
                return Created();
            }
            catch (InvalidOperationException e)
            {
                return BadRequest(e.Message);        
            }
        }

        [HttpPut]
        [Route("{idSubmission}/grade")]
        public async Task<ActionResult> GradeSubmission(int idSubmission, GradeSubmissionDto request)
        {
            try
            {
                await _submissionService.GradeSubmission(idSubmission, request);
                return NoContent();
            }
            catch (InvalidOperationException e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        [Route("{idSubmission}")]
        public async Task<ActionResult> DeleteSubmission(int idSubmission)
        {
            try
            {
                await _submissionService.DeleteSubmission(idSubmission);
                return NoContent();
            }
            catch (InvalidOperationException e)
            {
                return NotFound(e.Message);                
            }
            catch (InvalidDataException e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
