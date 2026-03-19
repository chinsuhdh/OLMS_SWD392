using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OLMS_Entities.Models;
using OLMS_Prepositories.Interface;

namespace OLMS_Prepositories
{
    public class AdminCourseRepository : IAdminCourseRepository
    {
        private readonly OLMSContext _context;
        public AdminCourseRepository(OLMSContext context) => _context = context;

        public IEnumerable<Course> GetAllCoursesAdmin() => _context.Courses.ToList();

        public Course? GetCourseById(int courseId) => _context.Courses.FirstOrDefault(c => c.CourseId == courseId);

        public bool UpdateCourse(Course course)
        {
            try { _context.Courses.Update(course); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public bool DeleteCourse(Course course)
        {
            try { _context.Courses.Remove(course); _context.SaveChanges(); return true; }
            catch { return false; }
        }


        // Thêm vào dưới cùng
        public IEnumerable<User> GetAllUsers() => _context.Users.ToList();

        public User? GetUserById(int userId) => _context.Users.FirstOrDefault(u => u.UserId == userId);

        public bool UpdateUser(User user)
        {
            try { _context.Users.Update(user); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public int GetTotalEnrollments() => _context.Enrollments.Count();


        public IEnumerable<Course> GetPendingCourses() => _context.Courses.Where(c => c.Status == "Draft" || c.Status == "Pending").ToList();

        public IEnumerable<Category> GetAllCategories() => _context.Categories.ToList();

        public Category? GetCategoryById(int categoryId) => _context.Categories.FirstOrDefault(c => c.CategoryId == categoryId);

        public bool CreateCategory(Category category)
        {
            try { _context.Categories.Add(category); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public bool UpdateCategory(Category category)
        {
            try { _context.Categories.Update(category); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public bool DeleteCategory(Category category)
        {
            try { _context.Categories.Remove(category); _context.SaveChanges(); return true; }
            catch { return false; }
        }
    }
}
