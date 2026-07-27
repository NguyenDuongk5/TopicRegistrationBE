using Microsoft.AspNetCore.Mvc;
using TopicRegistrationService.IService;


namespace TopicRegistrationApi.Controllers
{

    [ApiController]
    [Route("api/feedback")]

    public class FeedbackController : ControllerBase
    {

        private readonly IFeedbackService _feedbackService;


        public FeedbackController(
            IFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }



        // GET api/feedback/topic/{topicId}

        [HttpGet("topic/{topicId}")]

        public async Task<IActionResult> GetTopicFeedback(int topicId)
        {

            try
            {

                var result =
                    await _feedbackService.GetTopicFeedback(topicId);


                return Ok(result);

            }
            catch (Exception ex)
            {

                return BadRequest(new
                {
                    message = ex.Message
                });

            }

        }


    }

}