using Microsoft.EntityFrameworkCore;
using OLMS_Entities.Models;
using OLMS_Prepositories.Interface;

namespace OLMS_Prepositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly OLMSContext _context;
        public CourseRepository(OLMSContext context) => _context = context;

        public IEnumerable<Course> GetAllActiveCourses()
        {
            return _context.Courses.Where(c => c.Status == "Active").ToList();
        }

        public Course? GetCourseById(int courseId)
        {
            return _context.Courses.FirstOrDefault(c => c.CourseId == courseId);
        }

        public IEnumerable<Course> SearchAndFilterCourses(string? keyword, int? categoryId)
        {
            var query = _context.Courses.Where(c => c.Status == "Active").AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(c => c.Title.Contains(keyword) || c.Description.Contains(keyword));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(c => c.CategoryId == categoryId.Value);
            }

            return query.ToList();
        }

        public IEnumerable<Comment> GetCommentsByLessonId(int lessonId)
        {
            // Cần Include User để lấy tên và Role của người bình luận
            return _context.Comments
                .Include(c => c.User)
                .Where(c => c.LessonId == lessonId)
                .OrderByDescending(c => c.CreatedAt) // Mới nhất lên đầu
                .ToList();
        }
    }
}