using OLMS_Entities.Models;

namespace OLMS_Prepositories.Interface
{
    public interface ICourseRepository
    {
        IEnumerable<Course> GetAllActiveCourses();
        Course? GetCourseById(int courseId);

        IEnumerable<Course> SearchAndFilterCourses(string? keyword, int? categoryId);

        IEnumerable<Comment> GetCommentsByLessonId(int lessonId);
    }
}