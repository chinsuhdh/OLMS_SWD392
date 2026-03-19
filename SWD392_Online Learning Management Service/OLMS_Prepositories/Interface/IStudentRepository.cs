using System.Collections.Generic;
using OLMS_Entities.Models;

namespace OLMS_Prepositories.Interface
{
    public interface IStudentRepository
    {
        // Chức năng Course & Enrollment
        Course? GetCourseById(int courseId);
        bool IsStudentEnrolled(int studentId, int courseId);
        bool EnrollStudent(Enrollment enrollment);
        IEnumerable<Enrollment> GetEnrollmentsByStudent(int studentId);

        // Chức năng Assignment & Submission
        Assignment? GetAssignmentById(int assignmentId);
        Submission? GetSubmission(int studentId, int assignmentId);
        bool CreateSubmission(Submission submission);
        bool UpdateSubmission(Submission submission);

        // Thêm vào dưới cùng
        Quiz? GetQuizById(int quizId);
        List<Question> GetQuizQuestions(int quizId);
        bool SaveQuizResult(QuizResult result);

        Enrollment? GetEnrollment(int studentId, int courseId);
        bool UpdateEnrollment(Enrollment enrollment);

        IEnumerable<Material> GetMaterialsByLessonId(int lessonId);

        bool AddComment(Comment comment);

        Certificate? GetCertificate(int studentId, int courseId);
        IEnumerable<Certificate> GetCertificatesByStudent(int studentId);
        bool CreateCertificate(Certificate certificate);

        IEnumerable<Submission> GetSubmissionsByStudentAndCourse(int studentId, int courseId);
        IEnumerable<QuizResult> GetQuizResultsByStudentAndCourse(int studentId, int courseId);
    }
}