using Microsoft.AspNetCore.Mvc;
using TopicRegistration.Service.Base;

namespace TopicRegistration.Api.Base
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected IActionResult Success<T>(
            T data,
            string message = "Success")
        {
            return Ok(new ResponseModel<T>
            {
                Success = true,
                Message = message,
                Data = data
            });
        }

        protected IActionResult Fail(
            string message,
            int statusCode = 400)
        {
            return StatusCode(statusCode,
                new ResponseModel<object>
                {
                    Success = false,
                    Message = message,
                    Data = null
                });
        }
    }
}