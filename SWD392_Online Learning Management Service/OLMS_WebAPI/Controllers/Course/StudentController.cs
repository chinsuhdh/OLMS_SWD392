using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OLMS_Services.Interface;
using OLMS_Services.DTOs;

namespace OLMS_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService) => _studentService = studentService;

        [HttpPost("course/enroll")]
        public IActionResult EnrollCourse([FromBody] EnrollCourseRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");

            var result = _studentService.EnrollCourse(request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Ghi danh khóa học thành công!" });
        }

        [HttpGet("course/my-enrolled-courses")]
        public IActionResult GetEnrolledCourses()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");

            var courses = _studentService.GetEnrolledCourses(int.Parse(userIdClaim));
            return Ok(courses);
        }

        [HttpPost("assignment/submit")]
        public IActionResult SubmitAssignment([FromBody] SubmitAssignmentRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");

            var result = _studentService.SubmitAssignment(request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Nộp bài thành công!" });
        }

        // Thêm vào dưới cùng (Bên trong class)
        [HttpPost("quiz/submit")]
        public IActionResult SubmitQuiz([FromBody] SubmitQuizRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized();

            var result = _studentService.SubmitQuiz(request, int.Parse(userIdClaim));
            if (result.StartsWith("Lỗi") || result.StartsWith("Bạn")) return BadRequest(new { message = result });

            return Ok(new { message = "Nộp bài thành công!", detail = result });
        }

        [HttpPatch("course/update-progress")]
        public IActionResult UpdateProgress([FromBody] UpdateProgressRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized();

            var result = _studentService.UpdateProgress(request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Cập nhật tiến độ thành công!" });
        }

        [HttpGet("quiz/{quizId}")]
        public IActionResult GetQuizQuestions(int quizId)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);
            var questions = _studentService.GetQuizQuestions(quizId, userId);
            if (questions == null) return Forbid("Bạn không có quyền truy cập đề thi này.");
            return Ok(questions);
        }

        [HttpGet("lesson/{lessonId}/materials")]
        public IActionResult GetLessonMaterials(int lessonId)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized(new { message = "Token không hợp lệ." });

            var materials = _studentService.GetLessonMaterials(lessonId, int.Parse(userIdClaim));

            if (materials == null)
                return StatusCode(403, new { message = "Bạn chưa ghi danh hoặc bài giảng không tồn tại." });

            return Ok(materials);
        }

        [HttpPost("lesson/{lessonId}/comments")]
        public IActionResult AddComment(int lessonId, [FromBody] CreateCommentRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized(new { message = "Token không hợp lệ." });

            var result = _studentService.AddComment(lessonId, request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Đăng bình luận thành công!" });
        }

        [HttpPost("course/{courseId}/certificate/claim")]
        public IActionResult ClaimCertificate(int courseId)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized(new { message = "Token không hợp lệ." });

            var certificate = _studentService.ClaimCertificate(courseId, int.Parse(userIdClaim), out string errorMessage);

            if (certificate == null)
                return BadRequest(new { message = errorMessage });

            return Ok(new
            {
                message = "Chúc mừng bạn đã nhận được chứng chỉ!",
                data = certificate
            });
        }

        [HttpGet("certificates/my-certificates")]
        public IActionResult GetMyCertificates()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized(new { message = "Token không hợp lệ." });

            var certificates = _studentService.GetMyCertificates(int.Parse(userIdClaim));
            return Ok(certificates);
        }

        [HttpPost("course/{courseId}/calculate-grade")]
        public IActionResult CalculateGrade(int courseId)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized(new { message = "Token không hợp lệ." });

            var result = _studentService.CalculateFinalGrade(courseId, int.Parse(userIdClaim), out string errorMessage);

            if (result == null) return BadRequest(new { message = errorMessage });

            return Ok(new
            {
                message = "Tính điểm tổng kết khóa học thành công!",
                data = result
            });
        }
    }
}