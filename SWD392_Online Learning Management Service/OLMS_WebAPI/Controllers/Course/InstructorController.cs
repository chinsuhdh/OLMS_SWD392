using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OLMS_Services.Interface;
using OLMS_Services.DTOs;

namespace OLMS_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Instructor")]
    public class InstructorController : ControllerBase
    {
        private readonly IInstructorCourseService _instructorService;

        public InstructorController(IInstructorCourseService instructorService) => _instructorService = instructorService;

        // --- CÁC ENDPOINT CŨ CỦA COURSE VÀ LESSON ---
        [HttpPost("course/create")]
        public IActionResult CreateCourse([FromBody] CreateCourseRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");
            var result = _instructorService.CreateCourse(request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Tạo khóa học thành công! Khóa học đang ở trạng thái Draft." });
        }

        [HttpPut("course/update/{courseId}")]
        public IActionResult UpdateCourse(int courseId, [FromBody] UpdateCourseRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");
            var result = _instructorService.UpdateCourse(courseId, request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Cập nhật khóa học thành công!" });
        }

        [HttpDelete("course/delete/{courseId}")]
        public IActionResult DeleteCourse(int courseId)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");
            var result = _instructorService.DeleteCourse(courseId, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Xóa khóa học thành công!" });
        }

        [HttpPost("course/{courseId}/lessons")]
        public IActionResult AddLesson(int courseId, [FromBody] CreateLessonRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");
            var result = _instructorService.AddLesson(courseId, request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Thêm bài giảng thành công!" });
        }

        [HttpPut("course/lessons/update/{lessonId}")]
        public IActionResult UpdateLesson(int lessonId, [FromBody] UpdateLessonRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");
            var result = _instructorService.UpdateLesson(lessonId, request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Cập nhật bài giảng thành công!" });
        }

        [HttpDelete("course/lessons/delete/{lessonId}")]
        public IActionResult DeleteLesson(int lessonId)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");
            var result = _instructorService.DeleteLesson(lessonId, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Xóa bài giảng thành công!" });
        }

        [HttpGet("my-courses")]
        public IActionResult GetMyCourses()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");
            var courses = _instructorService.GetMyCourses(int.Parse(userIdClaim));
            return Ok(courses);
        }

        [HttpGet("course/{courseId}/students")]
        public IActionResult GetEnrolledStudents(int courseId)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");
            var students = _instructorService.GetEnrolledStudents(courseId, int.Parse(userIdClaim));
            return Ok(students);
        }

        // --- CÁC ENDPOINT MỚI CHO ASSIGNMENT VÀ GRADING ---
        [HttpPost("assignment/create")]
        public IActionResult CreateAssignment([FromBody] CreateAssignmentRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");

            var result = _instructorService.CreateAssignment(request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Tạo bài tập thành công!" });
        }

        [HttpPut("assignment/grade/{submissionId}")]
        public IActionResult GradeSubmission(int submissionId, [FromBody] GradeSubmissionRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized("Token không hợp lệ.");

            var result = _instructorService.GradeSubmission(submissionId, request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Chấm điểm thành công!" });
        }

        // Thêm vào dưới cùng (Bên trong class)
        [HttpPost("quiz/create")]
        public IActionResult CreateQuiz([FromBody] CreateQuizRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized();

            var result = _instructorService.CreateQuiz(request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Tạo Quiz thành công!" });
        }

        [HttpPost("lesson/{lessonId}/materials")]
        public IActionResult AddMaterial(int lessonId, [FromBody] CreateMaterialRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized(new { message = "Token không hợp lệ." });

            var result = _instructorService.AddMaterial(lessonId, request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Thêm tài liệu thành công!" });
        }

        [HttpDelete("material/delete/{materialId}")]
        public IActionResult DeleteMaterial(int materialId)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized(new { message = "Token không hợp lệ." });

            var result = _instructorService.DeleteMaterial(materialId, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Xóa tài liệu thành công!" });
        }

        [HttpPost("lesson/{lessonId}/comments")]
        public IActionResult AddComment(int lessonId, [FromBody] CreateCommentRequestDTO request)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return Unauthorized(new { message = "Token không hợp lệ." });

            var result = _instructorService.AddComment(lessonId, request, int.Parse(userIdClaim));
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Đăng phản hồi thành công!" });
        }
    }
}