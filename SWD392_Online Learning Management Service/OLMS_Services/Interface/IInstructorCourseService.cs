using System;
using System.Collections.Generic;
using OLMS_Services.DTOs;

namespace OLMS_Services.Interface
{
    public interface IInstructorCourseService
    {
        // Course & Lesson
        string CreateCourse(CreateCourseRequestDTO request, int instructorUserId);
        string UpdateCourse(int courseId, UpdateCourseRequestDTO request, int instructorUserId);
        string DeleteCourse(int courseId, int instructorUserId);
        string AddLesson(int courseId, CreateLessonRequestDTO request, int instructorUserId);
        string UpdateLesson(int lessonId, UpdateLessonRequestDTO request, int instructorUserId);
        string DeleteLesson(int lessonId, int instructorUserId);
        IEnumerable<CourseResponseDTO> GetMyCourses(int instructorUserId);
        IEnumerable<EnrolledStudentResponseDTO> GetEnrolledStudents(int courseId, int instructorUserId);

        // Assignment & Grading (Gộp vào)
        string CreateAssignment(CreateAssignmentRequestDTO request, int instructorUserId);
        string GradeSubmission(int submissionId, GradeSubmissionRequestDTO request, int instructorUserId);

        // Thêm vào dưới cùng
        string CreateQuiz(CreateQuizRequestDTO request, int instructorUserId);

        string AddMaterial(int lessonId, CreateMaterialRequestDTO request, int instructorUserId);
        string DeleteMaterial(int materialId, int instructorUserId);

        string AddComment(int lessonId, CreateCommentRequestDTO request, int instructorUserId);
    }
}