using System.Collections.Generic;
using OLMS_Services.DTOs;

namespace OLMS_Services.Interface
{
    public interface IStudentService
    {
        string EnrollCourse(EnrollCourseRequestDTO request, int studentUserId);
        IEnumerable<CourseResponseDTO> GetEnrolledCourses(int studentUserId);
        string SubmitAssignment(SubmitAssignmentRequestDTO request, int studentUserId);

        // Thêm vào dưới cùng
        string SubmitQuiz(SubmitQuizRequestDTO request, int studentUserId);

        string UpdateProgress(UpdateProgressRequestDTO request, int studentUserId);


        IEnumerable<QuizQuestionResponseDTO>? GetQuizQuestions(int quizId, int studentUserId);

        IEnumerable<MaterialDTO>? GetLessonMaterials(int lessonId, int studentUserId);

        string AddComment(int lessonId, CreateCommentRequestDTO request, int studentUserId);

        CertificateResponseDTO? ClaimCertificate(int courseId, int studentUserId, out string errorMessage);
        IEnumerable<CertificateResponseDTO> GetMyCertificates(int studentUserId);

        FinalGradeResponseDTO? CalculateFinalGrade(int courseId, int studentUserId, out string errorMessage);
    }
}