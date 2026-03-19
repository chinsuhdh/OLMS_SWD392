using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OLMS_Services.Interface;
using OLMS_Services.DTOs;

namespace OLMS_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        public CourseController(ICourseService courseService) => _courseService = courseService;

        [HttpGet("public-list")]
        [AllowAnonymous]
        public IActionResult GetPublicCourses() => Ok(_courseService.GetAllCourses());

        [HttpPost("enroll")]
        [Authorize(Roles = "Student")]
        public IActionResult EnrollCourse([FromBody] EnrollCourseRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");

            var result = _courseService.EnrollCourse(request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Ghi danh khóa học thành công!" });
        }

        [HttpGet("student/my-enrolled-courses")]
        [Authorize(Roles = "Student")]
        public IActionResult GetEnrolledCourses()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");
            return Ok(_courseService.GetEnrolledCourses(int.Parse(userIdClaim)));
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public IActionResult SearchCourses([FromQuery] string? keyword, [FromQuery] int? categoryId)
        {
            var courses = _courseService.SearchCourses(keyword, categoryId);
            return Ok(courses);
        }
        [HttpGet("{courseId}")]
        [AllowAnonymous]
        public IActionResult GetCourseDetails(int courseId)
        {
            var course = _courseService.GetCourseDetails(courseId);
            if (course == null) return NotFound("Khóa học không tồn tại hoặc chưa public.");
            return Ok(course);
        }

        // Lấy chi tiết bài học (Yêu cầu login & đã ghi danh)
        [HttpGet("lesson/{lessonId}")]
        [Authorize(Roles = "Student")]
        public IActionResult GetLessonDetail(int lessonId)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);
            var lesson = _courseService.GetLessonDetail(lessonId, userId);
            if (lesson == null) return Forbid("Bạn chưa ghi danh khóa học này hoặc bài giảng không tồn tại.");
            return Ok(lesson);
        }

        [HttpGet("lesson/{lessonId}/comments")]
        [Authorize] // Cả Instructor và Student đều gọi được, Service sẽ tự check quyền
        public IActionResult GetLessonComments(int lessonId)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized(new { message = "Token không hợp lệ." });

            var comments = _courseService.GetLessonComments(lessonId, int.Parse(userIdClaim));

            if (comments == null)
                return StatusCode(403, new { message = "Bạn không có quyền xem thảo luận của bài giảng này." });

            return Ok(comments);
        }
    }
}