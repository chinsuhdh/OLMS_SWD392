using Microsoft.EntityFrameworkCore;
using OLMS_Entities.Models;
using OLMS_Prepositories.Interface;
using OLMS_Services.DTOs;
using OLMS_Services.Interface;

namespace OLMS_Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepo;
        private readonly OLMSContext _context;

        public CourseService(ICourseRepository courseRepo, OLMSContext context)
        {
            _courseRepo = courseRepo;
            _context = context;
        }

        public IEnumerable<CourseResponseDTO> GetAllCourses()
        {
            var courses = _courseRepo.GetAllActiveCourses();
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

        public string EnrollCourse(EnrollCourseRequestDTO request, int studentUserId)
        {
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) return "Tài khoản của bạn chưa được thiết lập hồ sơ Học viên!";

            var course = _courseRepo.GetCourseById(request.CourseId);
            if (course == null) return "Không tìm thấy khóa học.";
            if (course.Status != "Active") return "Khóa học này hiện chưa mở đăng ký.";
            if (!string.IsNullOrEmpty(course.EnrollmentKey) && course.EnrollmentKey != request.EnrollmentKey)
                return "Mã ghi danh (Enrollment Key) không chính xác.";

            var existingEnrollment = _context.Enrollments.FirstOrDefault(e => e.StudentId == student.StudentId && e.CourseId == request.CourseId);
            if (existingEnrollment != null) return "Bạn đã ghi danh khóa học này rồi.";

            var newEnrollment = new Enrollment
            {
                StudentId = student.StudentId,
                CourseId = request.CourseId,
                Status = "Active",
                Progress = 0,
                EnrollDate = DateTime.Now
            };

            try
            {
                _context.Enrollments.Add(newEnrollment);
                _context.SaveChanges();
                return "Success";
            }
            catch { return "Lỗi hệ thống khi ghi danh!"; }
        }

        public IEnumerable<CourseResponseDTO> GetEnrolledCourses(int studentUserId)
        {
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) return new List<CourseResponseDTO>();

            var enrollments = _context.Enrollments.Include(e => e.Course)
                .Where(e => e.StudentId == student.StudentId).ToList();

            return enrollments.Where(e => e.Course != null).Select(e => new CourseResponseDTO
            {
                CourseId = e.Course!.CourseId,
                Title = e.Course.Title,
                Description = e.Course.Description,
                Price = e.Course.Price,
                ThumbnailUrl = e.Course.ThumbnailUrl,
                Status = e.Course.Status
            });
        }
        public IEnumerable<CourseResponseDTO> SearchCourses(string? keyword, int? categoryId)
        {
            var courses = _courseRepo.SearchAndFilterCourses(keyword, categoryId);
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

        public CourseDetailResponseDTO? GetCourseDetails(int courseId)
        {
            var course = _context.Courses
                .Include(c => c.Instructor).ThenInclude(i => i.User)
                .Include(c => c.Lessons)
                .FirstOrDefault(c => c.CourseId == courseId && c.Status == "Active");

            if (course == null) return null;

            return new CourseDetailResponseDTO
            {
                CourseId = course.CourseId,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                ThumbnailUrl = course.ThumbnailUrl,
                InstructorName = course.Instructor?.User?.FullName ?? "N/A",
                Syllabus = course.Lessons.Select(l => new LessonDTO
                {
                    LessonId = l.LessonId,
                    Title = l.Title
                }).ToList()
            };
        }

        public LessonDetailResponseDTO? GetLessonDetail(int lessonId, int studentUserId)
        {
            var lesson = _context.Lessons.Include(l => l.Course).FirstOrDefault(l => l.LessonId == lessonId);
            if (lesson == null) return null;

            // Check enrollment
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) return null;

            var isEnrolled = _context.Enrollments.Any(e => e.StudentId == student.StudentId && e.CourseId == lesson.CourseId);
            if (!isEnrolled) return null; // Hoặc throw exception/trả về string thông báo lỗi

            return new LessonDetailResponseDTO
            {
                LessonId = lesson.LessonId,
                Title = lesson.Title,
                Content = lesson.Content,
                VideoUrl = lesson.VideoUrl
            };
        }
        public IEnumerable<CommentResponseDTO>? GetLessonComments(int lessonId, int userId)
        {
            var lesson = _context.Lessons.FirstOrDefault(l => l.LessonId == lessonId);
            if (lesson == null) return null;

            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null) return null;

            // Kiểm tra quyền: Nếu là Student thì phải ghi danh rồi mới được xem Comment
            if (user.Role == "Student")
            {
                var student = _context.Students.FirstOrDefault(s => s.UserId == userId);
                if (student == null || !_context.Enrollments.Any(e => e.StudentId == student.StudentId && e.CourseId == lesson.CourseId && e.Status == "Active"))
                    return null; // Không có quyền
            }

            var comments = _courseRepo.GetCommentsByLessonId(lessonId);

            return comments.Select(c => new CommentResponseDTO
            {
                CommentId = c.CommentId, // Nếu DB bạn là ID thì đổi thành c.Id
                LessonId = c.LessonId ?? 0,
                UserId = c.UserId ?? 0,
                FullName = c.User?.FullName ?? "Unknown",
                Role = c.User?.Role ?? "Student",
                Content = c.Content,
                CreatedAt = c.CreatedAt ?? DateTime.Now
            });
        }
    }
}