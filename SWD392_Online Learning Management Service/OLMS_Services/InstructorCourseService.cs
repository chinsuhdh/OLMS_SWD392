using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OLMS_Entities.Models;
using OLMS_Prepositories.Interface;
using OLMS_Services.DTOs;
using OLMS_Services.Interface;

namespace OLMS_Services
{
    public class InstructorCourseService : IInstructorCourseService
    {
        private readonly IInstructorCourseRepository _instructorRepo;
        private readonly OLMSContext _context;

        public InstructorCourseService(IInstructorCourseRepository instructorRepo, OLMSContext context)
        {
            _instructorRepo = instructorRepo;
            _context = context;
        }

        // ================= COURSE & LESSON =================
        public string CreateCourse(CreateCourseRequestDTO request, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Tài khoản của bạn chưa được thiết lập hồ sơ Giảng viên!";

            var newCourse = new Course
            {
                Title = request.Title,
                Description = request.Description,
                Price = request.Price,
                CategoryId = request.CategoryId,
                ThumbnailUrl = request.ThumbnailUrl,
                EnrollmentKey = request.EnrollmentKey,
                InstructorId = instructor.InstructorId,
                Status = "Draft",
                CreatedAt = DateTime.Now
            };

            return _instructorRepo.CreateCourse(newCourse) ? "Success" : "Lỗi khi tạo khóa học vào Database!";
        }

        public string UpdateCourse(int courseId, UpdateCourseRequestDTO request, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Tài khoản không phải là Giảng viên!";

            var course = _instructorRepo.GetCourseById(courseId);
            if (course == null) return "Không tìm thấy khóa học.";
            if (course.InstructorId != instructor.InstructorId) return "Bạn không có quyền chỉnh sửa khóa học này.";

            course.Title = request.Title; course.Description = request.Description; course.Price = request.Price;
            course.CategoryId = request.CategoryId; course.ThumbnailUrl = request.ThumbnailUrl;
            course.EnrollmentKey = request.EnrollmentKey; course.Status = request.Status;

            return _instructorRepo.UpdateCourse(course) ? "Success" : "Lỗi khi cập nhật khóa học!";
        }

        public string DeleteCourse(int courseId, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Tài khoản không phải là Giảng viên!";

            var course = _instructorRepo.GetCourseById(courseId);
            if (course == null) return "Không tìm thấy khóa học.";
            if (course.InstructorId != instructor.InstructorId) return "Bạn không có quyền xóa khóa học này.";

            return _instructorRepo.DeleteCourse(course) ? "Success" : "Lỗi khi xóa khóa học!";
        }

        public string AddLesson(int courseId, CreateLessonRequestDTO request, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Tài khoản không phải là Giảng viên!";

            var course = _instructorRepo.GetCourseById(courseId);
            if (course == null) return "Không tìm thấy khóa học.";
            if (course.InstructorId != instructor.InstructorId) return "Bạn không có quyền thêm bài giảng vào khóa học này.";

            var newLesson = new Lesson { CourseId = courseId, Title = request.Title, Content = request.Content, VideoUrl = request.VideoUrl };

            try { _context.Lessons.Add(newLesson); _context.SaveChanges(); return "Success"; }
            catch { return "Lỗi khi lưu bài giảng vào Database!"; }
        }

        public string UpdateLesson(int lessonId, UpdateLessonRequestDTO request, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Tài khoản không phải là Giảng viên!";

            var lesson = _context.Lessons.FirstOrDefault(l => l.LessonId == lessonId);
            if (lesson == null) return "Không tìm thấy bài giảng.";

            var course = _instructorRepo.GetCourseById(lesson.CourseId ?? 0);
            if (course == null || course.InstructorId != instructor.InstructorId) return "Bạn không có quyền chỉnh sửa bài giảng này.";

            lesson.Title = request.Title; lesson.Content = request.Content; lesson.VideoUrl = request.VideoUrl;

            try { _context.Lessons.Update(lesson); _context.SaveChanges(); return "Success"; }
            catch { return "Lỗi khi cập nhật bài giảng!"; }
        }

        public string DeleteLesson(int lessonId, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Tài khoản không phải là Giảng viên!";

            var lesson = _context.Lessons.FirstOrDefault(l => l.LessonId == lessonId);
            if (lesson == null) return "Không tìm thấy bài giảng.";

            var course = _instructorRepo.GetCourseById(lesson.CourseId ?? 0);
            if (course == null || course.InstructorId != instructor.InstructorId) return "Bạn không có quyền xóa bài giảng này.";

            try { _context.Lessons.Remove(lesson); _context.SaveChanges(); return "Success"; }
            catch { return "Lỗi khi xóa bài giảng!"; }
        }

        public IEnumerable<CourseResponseDTO> GetMyCourses(int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return new List<CourseResponseDTO>();

            var courses = _instructorRepo.GetCoursesByInstructor(instructor.InstructorId);
            return courses.Select(c => new CourseResponseDTO
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                Price = c.Price,
                ThumbnailUrl = c.ThumbnailUrl,
                Status = c.Status
            });
        }

        public IEnumerable<EnrolledStudentResponseDTO> GetEnrolledStudents(int courseId, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return new List<EnrolledStudentResponseDTO>();

            var course = _instructorRepo.GetCourseById(courseId);
            if (course == null || course.InstructorId != instructor.InstructorId) return new List<EnrolledStudentResponseDTO>();

            var enrollments = _context.Enrollments.Include(e => e.Student).ThenInclude(s => s.User).Where(e => e.CourseId == courseId).ToList();

            return enrollments.Select(e => new EnrolledStudentResponseDTO
            {
                StudentId = e.StudentId ?? 0,
                FullName = e.Student?.User?.FullName ?? "Unknown",
                Email = e.Student?.User?.Email ?? "Unknown",
                StudentCode = e.Student?.StudentCode,
                EnrollDate = e.EnrollDate,
                Progress = e.Progress
            });
        }

        // ================= ASSIGNMENT & GRADING (GỘP VÀO) =================
        public string CreateAssignment(CreateAssignmentRequestDTO request, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Tài khoản chưa thiết lập hồ sơ Giảng viên!";

            var course = _instructorRepo.GetCourseById(request.CourseId);
            if (course == null || course.InstructorId != instructor.InstructorId)
                return "Bạn không có quyền tạo bài tập cho khóa học này.";

            var newAssignment = new Assignment
            {
                CourseId = request.CourseId,
                Title = request.Title,
                Description = request.Description,
                Deadline = request.Deadline
            };

            return _instructorRepo.CreateAssignment(newAssignment) ? "Success" : "Lỗi khi tạo bài tập!";
        }

        public string GradeSubmission(int submissionId, GradeSubmissionRequestDTO request, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Tài khoản không phải là Giảng viên!";

            var submission = _instructorRepo.GetSubmissionById(submissionId);
            if (submission == null) return "Không tìm thấy bài nộp.";

            var assignment = _instructorRepo.GetAssignmentById(submission.AssignmentId ?? 0);
            if (assignment == null) return "Không tìm thấy thông tin bài tập.";

            var course = _instructorRepo.GetCourseById(assignment.CourseId ?? 0);
            if (course == null || course.InstructorId != instructor.InstructorId)
                return "Bạn không có quyền chấm bài này.";

            submission.Grade = request.Grade;
            submission.InstructorFeedback = request.InstructorFeedback;

            return _instructorRepo.UpdateSubmission(submission) ? "Success" : "Lỗi khi lưu điểm!";
        }

        // Thêm vào dưới cùng
        public string CreateQuiz(CreateQuizRequestDTO request, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Lỗi xác thực.";

            var course = _instructorRepo.GetCourseById(request.CourseId);
            if (course == null || course.InstructorId != instructor.InstructorId)
                return "Bạn không có quyền tạo Quiz cho khóa này.";

            var quiz = new Quiz
            {
                CourseId = request.CourseId,
                Title = request.Title,
                TimeLimitMinutes = request.TimeLimitMinutes,
                PassingScore = request.PassingScore
            };

            var questions = request.Questions.Select(q => new Question
            {
                QuestionText = q.QuestionText,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                CorrectAnswer = q.CorrectAnswer,
                Points = q.Points
            }).ToList();

            return _instructorRepo.CreateQuiz(quiz, questions) ? "Success" : "Lỗi tạo bài Quiz.";
        }

        public string AddMaterial(int lessonId, CreateMaterialRequestDTO request, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Tài khoản không hợp lệ.";

            var lesson = _context.Lessons.FirstOrDefault(l => l.LessonId == lessonId);
            if (lesson == null) return "Không tìm thấy bài giảng.";

            var course = _instructorRepo.GetCourseById(lesson.CourseId ?? 0);
            if (course == null || course.InstructorId != instructor.InstructorId)
                return "Bạn không có quyền thêm tài liệu vào bài giảng này.";

            var material = new Material
            {
                LessonId = lessonId,
                FileName = request.Title,
                FileUrl = request.FileUrl
            };

            return _instructorRepo.CreateMaterial(material) ? "Success" : "Lỗi khi lưu tài liệu!";
        }

        public string DeleteMaterial(int materialId, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            if (instructor == null) return "Tài khoản không hợp lệ.";

            var material = _instructorRepo.GetMaterialById(materialId);
            if (material == null) return "Không tìm thấy tài liệu.";

            var lesson = _context.Lessons.FirstOrDefault(l => l.LessonId == material.LessonId);
            if (lesson == null) return "Dữ liệu bài giảng bị lỗi.";

            var course = _instructorRepo.GetCourseById(lesson.CourseId ?? 0);
            if (course == null || course.InstructorId != instructor.InstructorId)
                return "Bạn không có quyền xóa tài liệu này.";

            return _instructorRepo.DeleteMaterial(material) ? "Success" : "Lỗi khi xóa tài liệu!";
        }

        public string AddComment(int lessonId, CreateCommentRequestDTO request, int instructorUserId)
        {
            var instructor = _context.Instructors.FirstOrDefault(i => i.UserId == instructorUserId);
            var lesson = _context.Lessons.FirstOrDefault(l => l.LessonId == lessonId);

            if (instructor == null || lesson == null) return "Dữ liệu không hợp lệ.";

            var course = _instructorRepo.GetCourseById(lesson.CourseId ?? 0);
            if (course == null || course.InstructorId != instructor.InstructorId)
                return "Bạn không có quyền bình luận trong bài giảng này.";

            var comment = new Comment
            {
                LessonId = lessonId,
                UserId = instructorUserId, // Gắn ID của Giảng viên
                Content = request.Content,
                CreatedAt = DateTime.Now
            };

            return _instructorRepo.AddComment(comment) ? "Success" : "Lỗi khi đăng bình luận.";
        }
    }
}