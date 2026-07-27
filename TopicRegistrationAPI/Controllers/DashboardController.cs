using Microsoft.AspNetCore.Mvc;
using TopicRegistrationService.IService;
using TopicRegistrationService.Service;


namespace TopicRegistrationAPI.Controllers
{

    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {

        private readonly IDashboardService _service;


        public DashboardController(
            IDashboardService service
        )
        {
            _service = service;
        }



        [HttpGet("lecturer/{id}")]
        public async Task<IActionResult>
            GetLecturerDashboard(int id)
        {

            var result =
                await _service
                .GetLecturerDashboard(id);


            return Ok(result);

        }
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetStudentDashboard(
    int studentId)
        {
            var result =
                await _service.GetStudentDashboard(studentId);

            return Ok(result);
        }
    }

}