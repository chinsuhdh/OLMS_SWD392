using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OLMS_Services.DTOs;

namespace OLMS_Services.Interface
{
    public interface IAdminCourseService
    {
        IEnumerable<CourseResponseDTO> GetAllCoursesForAdmin();
        string AdminUpdateCourseStatus(int courseId, string status);
        string AdminDeleteCourse(int courseId);


        // Thêm vào dưới cùng
        IEnumerable<UserResponseDTO> GetAllUsers();
        string ToggleUserStatus(int userId);
        SystemReportDTO GetSystemReport();

        IEnumerable<CourseResponseDTO> GetPendingCourses();
        string ApproveCourse(int courseId);

        IEnumerable<CategoryDTO> GetAllCategories();
        string CreateCategory(CategoryDTO request);
        string UpdateCategory(int categoryId, CategoryDTO request);
        string DeleteCategory(int categoryId);


        string CreateUser(CreateUserRequestDTO request);
    }
}
