using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OLMS_Entities.Models;
using OLMS_Prepositories.Interface;

namespace OLMS_Prepositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly OLMSContext _context;
        public StudentRepository(OLMSContext context) => _context = context;

        // --- COURSE & ENROLLMENT ---
        public Course? GetCourseById(int courseId) =>
            _context.Courses.FirstOrDefault(c => c.CourseId == courseId);

        public bool IsStudentEnrolled(int studentId, int courseId) =>
            _context.Enrollments.Any(e => e.StudentId == studentId && e.CourseId == courseId && e.Status == "Active");

        public bool EnrollStudent(Enrollment enrollment)
        {
            try { _context.Enrollments.Add(enrollment); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public IEnumerable<Enrollment> GetEnrollmentsByStudent(int studentId) =>
            _context.Enrollments.Include(e => e.Course).Where(e => e.StudentId == studentId).ToList();

        // --- ASSIGNMENT & SUBMISSION ---
        public Assignment? GetAssignmentById(int assignmentId) =>
            _context.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);

        public Submission? GetSubmission(int studentId, int assignmentId) =>
            _context.Submissions.FirstOrDefault(s => s.StudentId == studentId && s.AssignmentId == assignmentId);

        public bool CreateSubmission(Submission submission)
        {
            try { _context.Submissions.Add(submission); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public bool UpdateSubmission(Submission submission)
        {
            try { _context.Submissions.Update(submission); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        // Thêm vào dưới cùng
        public Quiz? GetQuizById(int quizId) => _context.Quizzes.FirstOrDefault(q => q.QuizId == quizId);

        public List<Question> GetQuizQuestions(int quizId) => _context.Questions.Where(q => q.QuizId == quizId).ToList();

        public bool SaveQuizResult(QuizResult result)
        {
            try { _context.QuizResults.Add(result); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public Enrollment? GetEnrollment(int studentId, int courseId) =>
            _context.Enrollments.FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId);

        public bool UpdateEnrollment(Enrollment enrollment)
        {
            try { _context.Enrollments.Update(enrollment); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public IEnumerable<Material> GetMaterialsByLessonId(int lessonId) =>
    _context.Materials.Where(m => m.LessonId == lessonId).ToList();


        public bool AddComment(Comment comment)
        {
            try { _context.Comments.Add(comment); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public Certificate? GetCertificate(int studentId, int courseId)
        {
            return _context.Certificates.FirstOrDefault(c => c.StudentId == studentId && c.CourseId == courseId);
        }

        public IEnumerable<Certificate> GetCertificatesByStudent(int studentId)
        {
            // Cần Include Course để lấy tên khóa học
            return _context.Certificates.Include(c => c.Course)
                   .Where(c => c.StudentId == studentId).ToList();
        }

        public bool CreateCertificate(Certificate certificate)
        {
            try { _context.Certificates.Add(certificate); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public IEnumerable<Submission> GetSubmissionsByStudentAndCourse(int studentId, int courseId)
        {
            // Include Assignment để có thể lọc theo CourseId
            return _context.Submissions
                .Include(s => s.Assignment)
                .Where(s => s.StudentId == studentId && s.Assignment!.CourseId == courseId)
                .ToList();
        }

        public IEnumerable<QuizResult> GetQuizResultsByStudentAndCourse(int studentId, int courseId)
        {
            // Include Quiz để lọc theo CourseId
            return _context.QuizResults
                .Include(q => q.Quiz)
                .Where(q => q.StudentId == studentId && q.Quiz!.CourseId == courseId)
                .ToList();
        }
    }
}