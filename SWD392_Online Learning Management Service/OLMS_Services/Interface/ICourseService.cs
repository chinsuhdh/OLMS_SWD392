using OLMS_Services.DTOs;

namespace OLMS_Services.Interface
{
    public interface ICourseService
    {
        IEnumerable<CourseResponseDTO> GetAllCourses();
        string EnrollCourse(EnrollCourseRequestDTO request, int studentUserId);
        IEnumerable<CourseResponseDTO> GetEnrolledCourses(int studentUserId);

        IEnumerable<CourseResponseDTO> SearchCourses(string? keyword, int? categoryId);

        CourseDetailResponseDTO? GetCourseDetails(int courseId);
        LessonDetailResponseDTO? GetLessonDetail(int lessonId, int studentUserId);

        IEnumerable<CommentResponseDTO>? GetLessonComments(int lessonId, int userId);
    }
}