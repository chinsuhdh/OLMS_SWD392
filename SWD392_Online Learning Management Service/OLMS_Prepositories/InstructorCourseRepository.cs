using System;
using System.Collections.Generic;
using System.Linq;
using OLMS_Entities.Models;
using OLMS_Prepositories.Interface;

namespace OLMS_Prepositories
{
    public class InstructorCourseRepository : IInstructorCourseRepository
    {
        private readonly OLMSContext _context;
        public InstructorCourseRepository(OLMSContext context) => _context = context;

        // --- COURSE ---
        public Course? GetCourseById(int courseId) => _context.Courses.FirstOrDefault(c => c.CourseId == courseId);

        public IEnumerable<Course> GetCoursesByInstructor(int instructorId) => _context.Courses.Where(c => c.InstructorId == instructorId).ToList();

        public bool CreateCourse(Course newCourse)
        {
            try { _context.Courses.Add(newCourse); _context.SaveChanges(); return true; }
            catch { return false; }
        }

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

        // --- ASSIGNMENT & SUBMISSION (GỘP VÀO) ---
        public bool CreateAssignment(Assignment assignment)
        {
            try { _context.Assignments.Add(assignment); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public Submission? GetSubmissionById(int submissionId) => _context.Submissions.FirstOrDefault(s => s.SubmissionId == submissionId);

        public Assignment? GetAssignmentById(int assignmentId) => _context.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);

        public bool UpdateSubmission(Submission submission)
        {
            try { _context.Submissions.Update(submission); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        // Thêm vào dưới cùng
        public bool CreateQuiz(Quiz quiz, List<Question> questions)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _context.Quizzes.Add(quiz);
                _context.SaveChanges(); // Để lấy QuizID

                foreach (var q in questions) { q.QuizId = quiz.QuizId; }
                _context.Questions.AddRange(questions);
                _context.SaveChanges();

                transaction.Commit();
                return true;
            }
            catch { transaction.Rollback(); return false; }
        }

        public bool CreateMaterial(Material material)
        {
            try { _context.Materials.Add(material); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public Material? GetMaterialById(int materialId) =>
            _context.Materials.FirstOrDefault(m => m.MaterialId == materialId);

        public bool DeleteMaterial(Material material)
        {
            try { _context.Materials.Remove(material); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public bool AddComment(Comment comment)
        {
            try { _context.Comments.Add(comment); _context.SaveChanges(); return true; }
            catch { return false; }
        }
    }
}