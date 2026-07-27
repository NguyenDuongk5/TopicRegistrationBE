using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TopicRegistrationService.DTOs.Attachment;
using TopicRegistrationService.IService;
using TopicRegistrationService.Service;


namespace TopicRegistrationAPI.Controllers
{

    [ApiController]
    [Route("api/attachment")]
    public class AttachmentController : ControllerBase
    {
        //[Authorize(Roles = "Lecturer,Admin")]
        [HttpGet("lecturer/{lecturerId}")]
        public async Task<IActionResult> GetLecturerAttachments(int lecturerId)
        {
            var result = await _service.GetLecturerAttachments(lecturerId);
            return Ok(result);
        }


        private readonly IAttachmentService _service;


        public AttachmentController(
        IAttachmentService service)
        {
            _service = service;
        }
        /// <summary>
        /// Danh sách tài liệu của đề tài
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAttachments(
            [FromQuery] StudentAttachmentSearchDTO search)
        {
            var result =
                await _service.GetAttachments(search);

            return Ok(result);
        }
        /// <summary>
        /// Chi tiết tài liệu
        /// </summary>
        [HttpGet("{fileId}")]
        public async Task<IActionResult> GetDetail(
            int fileId,
            [FromQuery] int studentId)
        {
            var result =
                await _service.GetAttachmentDetail(
                    fileId,
                    studentId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
        /// <summary>
        /// Upload tài liệu
        /// </summary>
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] UploadAttachmentDTO dto)
        {
            if (dto.File == null)
                return BadRequest("Chưa chọn file");


            // lấy user đang đăng nhập
            dto.UploaderID = dto.UploaderID;


            await _service.Upload(dto);

            return Ok(new
            {
                message = "Upload thành công"
            });
        }



        [HttpGet("topic/{topicId}")]
        public async Task<IActionResult>
        GetByTopic(int topicId)
        {

            return Ok(
            await _service.GetByTopic(topicId)
            );

        }

        [HttpGet("group/{groupId:int}")]
        public async Task<IActionResult> GetByGroup(
            int groupId,
            [FromQuery] int studentId)
        {
            return Ok(await _service.GetByGroup(groupId, studentId));
        }


        /// <summary>
        /// Xóa tài liệu
        /// </summary>
        [HttpDelete("{fileId}")]
        public async Task<IActionResult> Delete(
            int fileId,
            [FromQuery] int studentId)
        {
            await _service.DeleteAttachment(
                fileId,
                studentId);

            return Ok(new
            {
                Message = "Đã xóa tài liệu."
            });
        }

      




        [HttpDelete("admin/{id:int}")]
        public async Task<IActionResult>
        Delete(int id)
        {

            await _service.Delete(id);


            return Ok(new
            {
                message = "Xóa thành công"
            });

        }





        //[HttpPost("feedback")]
        //public async Task<IActionResult>
        //Feedback(
        //CreateFeedbackDTO dto)
        //{

        //    await _service.AddFeedback(dto);


        //    return Ok(new
        //    {
        //        message = "Đã nhận xét"
        //    });

        //}
        [HttpGet("{fileId}/feedback")]
        public async Task<IActionResult> GetFeedback(
    int fileId)
        {
            var result =
                await _service.GetFeedbacks(fileId);

            return Ok(result);
        }
        [HttpPost("feedback")]
        public async Task<IActionResult> CreateFeedback(StudentCreateFeedbackDTO dto)
        {
            var id =
                await _service.CreateFeedback(dto);

            return Ok(new
            {
                FeedbackID = id
            });
        }
        [HttpDelete("feedback/{feedbackId}")]
        public async Task<IActionResult> DeleteFeedback(
    int feedbackId,
    [FromQuery] int lecturerId)
        {
            await _service.DeleteFeedback(
                feedbackId,
                lecturerId);

            return Ok();
        }

    }

}
