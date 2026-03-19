using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OLMS_Entities.Models;

namespace OLMS_Prepositories.Interface
{
    public interface IAdminCourseRepository
    {
        IEnumerable<Course> GetAllCoursesAdmin();
        Course? GetCourseById(int courseId);
        bool UpdateCourse(Course course);
        bool DeleteCourse(Course course);


        // Thêm vào dưới cùng
        IEnumerable<User> GetAllUsers();
        User? GetUserById(int userId);
        bool UpdateUser(User user);
        int GetTotalEnrollments();

        // Phê duyệt
        IEnumerable<Course> GetPendingCourses();
        // Danh mục
        IEnumerable<Category> GetAllCategories();
        Category? GetCategoryById(int categoryId);
        bool CreateCategory(Category category);
        bool UpdateCategory(Category category);
        bool DeleteCategory(Category category);
    }
}
