using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OLMS_Entities.Models;
using OLMS_Prepositories;
using OLMS_Prepositories.Interface;
using OLMS_Services.DTOs;
using OLMS_Services.Interface;
using OLMS_Services.Utils;

namespace OLMS_Services
{
    public class AdminCourseService : IAdminCourseService
    {
        private readonly IAdminCourseRepository _adminRepo;
        private readonly IUserRepository _userRepo;
        public AdminCourseService(IAdminCourseRepository adminRepo, IUserRepository userRepo)
        {
            _adminRepo = adminRepo;
            _userRepo = userRepo;
        }

        public IEnumerable<CourseResponseDTO> GetAllCoursesForAdmin()
        {
            var courses = _adminRepo.GetAllCoursesAdmin();
            return courses.Select(c => new CourseResponseDTO
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                Price = c.Price,
                ThumbnailUrl = c.ThumbnailUrl,
                Status = c.Status
            });
        }

        public string AdminUpdateCourseStatus(int courseId, string status)
        {
            var course = _adminRepo.GetCourseById(courseId);
            if (course == null) return "Không tìm thấy khóa học.";

            course.Status = status;
            return _adminRepo.UpdateCourse(course) ? "Success" : "Lỗi khi cập nhật trạng thái khóa học!";
        }

        public string AdminDeleteCourse(int courseId)
        {
            var course = _adminRepo.GetCourseById(courseId);
            if (course == null) return "Không tìm thấy khóa học.";

            return _adminRepo.DeleteCourse(course) ? "Success" : "Lỗi khi xóa khóa học!";
        }

        // Thêm vào dưới cùng
        public IEnumerable<UserResponseDTO> GetAllUsers()
        {
            return _adminRepo.GetAllUsers().Select(u => new UserResponseDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                Status = u.Status
            });
        }

        public string ToggleUserStatus(int userId)
        {
            var user = _adminRepo.GetUserById(userId);
            if (user == null) return "Không tìm thấy người dùng.";
            if (user.Role == "Admin") return "Không thể khóa tài khoản Admin.";

            user.Status = user.Status == "Active" ? "Banned" : "Active";
            return _adminRepo.UpdateUser(user) ? "Success" : "Lỗi cập nhật trạng thái.";
        }

        public SystemReportDTO GetSystemReport()
        {
            return new SystemReportDTO
            {
                TotalUsers = _adminRepo.GetAllUsers().Count(),
                TotalActiveCourses = _adminRepo.GetAllCoursesAdmin().Count(c => c.Status == "Active"),
                TotalEnrollments = _adminRepo.GetTotalEnrollments()
            };
        }

        public IEnumerable<CourseResponseDTO> GetPendingCourses()
        {
            return _adminRepo.GetPendingCourses().Select(c => new CourseResponseDTO
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Status = c.Status
            });
        }

        public string ApproveCourse(int courseId)
        {
            var course = _adminRepo.GetCourseById(courseId);
            if (course == null) return "Không tìm thấy khóa học.";
            course.Status = "Active";
            return _adminRepo.UpdateCourse(course) ? "Success" : "Lỗi duyệt khóa học.";
        }

        public IEnumerable<CategoryDTO> GetAllCategories()
        {
            return _adminRepo.GetAllCategories().Select(c => new CategoryDTO
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description
            });
        }

        public string CreateCategory(CategoryDTO request)
        {
            var cat = new Category { CategoryName = request.CategoryName, Description = request.Description };
            return _adminRepo.CreateCategory(cat) ? "Success" : "Lỗi tạo danh mục.";
        }

        public string UpdateCategory(int categoryId, CategoryDTO request)
        {
            var cat = _adminRepo.GetCategoryById(categoryId);
            if (cat == null) return "Không tìm thấy danh mục.";
            cat.CategoryName = request.CategoryName; cat.Description = request.Description;
            return _adminRepo.UpdateCategory(cat) ? "Success" : "Lỗi cập nhật danh mục.";
        }

        public string DeleteCategory(int categoryId)
        {
            var cat = _adminRepo.GetCategoryById(categoryId);
            if (cat == null) return "Không tìm thấy danh mục.";
            return _adminRepo.DeleteCategory(cat) ? "Success" : "Lỗi xóa danh mục (Có thể do đang có khóa học tham chiếu).";
        }

        public string CreateUser(CreateUserRequestDTO request)
        {
            // Kiểm tra email trùng
            var existingUser = _userRepo.GetUserByEmail(request.Email);
            if (existingUser != null) return "Email đã tồn tại.";

            // Tạo entity User
            var newUser = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                Password = HashHelper.GetMD5Hash(request.Password),
                PhoneNumber = request.PhoneNumber,
                Role = request.Role,
                Status = "Active",
                CreatedAt = DateTime.Now
            };

            // Lưu xuống DB tùy theo Role
            if (request.Role == "Instructor")
            {
                // Khởi tạo rỗng, EF Core sẽ tự map UserId
                var newInstructor = new Instructor();

                bool isSuccess = _userRepo.CreateInstructorAccount(newUser, newInstructor);
                return isSuccess ? "Success" : "Lỗi khi tạo tài khoản Giảng viên.";
            }
            else if (request.Role == "Student")
            {
                var newStudent = new Student
                {
                    StudentCode = "ST" + DateTime.Now.Ticks.ToString().Substring(10),
                    Gpa = 0.0
                };
                bool isSuccess = _userRepo.CreateStudentAccount(newUser, newStudent);
                return isSuccess ? "Success" : "Lỗi khi tạo tài khoản Học viên.";
            }
            else
            {
                // Nếu là Admin thì chỉ lưu vào bảng User, không cần bảng phụ
                // (Lưu ý: Bạn cần có hàm _adminRepo.CreateUser(newUser) hoặc _userRepo.CreateAdmin(...) 
                // nhưng tạm thời có thể mượn context để add hoặc bổ sung vào Repo sau)
                return "Hệ thống hiện tại chỉ hỗ trợ tạo Instructor và Student qua API này.";
            }
        }
    }
}
