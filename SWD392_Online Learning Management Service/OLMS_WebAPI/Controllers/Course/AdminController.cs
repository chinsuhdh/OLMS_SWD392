using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OLMS_Services.Interface;
using OLMS_Services.DTOs;

namespace OLMS_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminCourseService _adminService;
        public AdminController(IAdminCourseService adminService) => _adminService = adminService;

        [HttpGet("courses/all")]
        public IActionResult GetAllCoursesAdmin() => Ok(_adminService.GetAllCoursesForAdmin());

        [HttpPatch("courses/update-status/{courseId}")]
        public IActionResult AdminUpdateStatus(int courseId, [FromBody] UpdateCourseStatusRequestDTO request)
        {
            var result = _adminService.AdminUpdateCourseStatus(courseId, request.Status);
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Đổi trạng thái khóa học thành công!" });
        }

        [HttpDelete("courses/delete/{courseId}")]
        public IActionResult AdminDeleteCourse(int courseId)
        {
            var result = _adminService.AdminDeleteCourse(courseId);
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Admin xóa khóa học thành công!" });
        }

        // Thêm vào dưới cùng (Bên trong class)
        [HttpGet("users")]
        public IActionResult GetAllUsers() => Ok(_adminService.GetAllUsers());

        [HttpPatch("users/toggle-status/{userId}")]
        public IActionResult ToggleUserStatus(int userId)
        {
            var result = _adminService.ToggleUserStatus(userId);
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Cập nhật trạng thái người dùng thành công!" });
        }

        [HttpGet("report")]
        public IActionResult GetSystemReport() => Ok(_adminService.GetSystemReport());

        [HttpGet("courses/pending")]
        public IActionResult GetPendingCourses() => Ok(_adminService.GetPendingCourses());

        [HttpPatch("courses/approve/{courseId}")]
        public IActionResult ApproveCourse(int courseId)
        {
            var result = _adminService.ApproveCourse(courseId);
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Đã duyệt khóa học thành Active!" });
        }

        [HttpGet("categories")]
        [AllowAnonymous] // Cho phép cả hệ thống xem danh mục
        public IActionResult GetAllCategories() => Ok(_adminService.GetAllCategories());

        [HttpPost("categories")]
        public IActionResult CreateCategory([FromBody] CategoryDTO request)
        {
            var result = _adminService.CreateCategory(request);
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Tạo danh mục thành công!" });
        }

        [HttpPut("categories/{categoryId}")]
        public IActionResult UpdateCategory(int categoryId, [FromBody] CategoryDTO request)
        {
            var result = _adminService.UpdateCategory(categoryId, request);
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Cập nhật danh mục thành công!" });
        }

        [HttpDelete("categories/{categoryId}")]
        public IActionResult DeleteCategory(int categoryId)
        {
            var result = _adminService.DeleteCategory(categoryId);
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = "Xóa danh mục thành công!" });
        }

        [HttpPost("users/create")]
        public IActionResult CreateUser([FromBody] CreateUserRequestDTO request)
        {
            var result = _adminService.CreateUser(request);
            if (result != "Success") return BadRequest(new { message = result });
            return Ok(new { message = $"Đã tạo tài khoản {request.Role} thành công!" });
        }
    }
}