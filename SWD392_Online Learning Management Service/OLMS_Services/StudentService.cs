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
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        private readonly OLMSContext _context;

        public StudentService(IStudentRepository repo, OLMSContext context)
        {
            _repo = repo;
            _context = context;
        }

        // ================= COURSE ENROLLMENT =================
        public string EnrollCourse(EnrollCourseRequestDTO request, int studentUserId)
        {
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) return "Tài khoản của bạn chưa được thiết lập hồ sơ Học viên!";

            var course = _repo.GetCourseById(request.CourseId);
            if (course == null) return "Không tìm thấy khóa học.";

            if (course.Status != "Active") return "Khóa học này hiện chưa mở đăng ký.";

            if (!string.IsNullOrEmpty(course.EnrollmentKey) && course.EnrollmentKey != request.EnrollmentKey)
                return "Mã ghi danh (Enrollment Key) không chính xác.";

            if (_repo.IsStudentEnrolled(student.StudentId, request.CourseId))
                return "Bạn đã ghi danh khóa học này rồi.";

            var newEnrollment = new Enrollment
            {
                StudentId = student.StudentId,
                CourseId = request.CourseId,
                Status = "Active",
                Progress = 0,
                EnrollDate = DateTime.Now
            };

            return _repo.EnrollStudent(newEnrollment) ? "Success" : "Lỗi hệ thống khi ghi danh!";
        }

        public IEnumerable<CourseResponseDTO> GetEnrolledCourses(int studentUserId)
        {
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) return new List<CourseResponseDTO>();

            var enrollments = _repo.GetEnrollmentsByStudent(student.StudentId);

            return enrollments.Where(e => e.Course != null).Select(e => new CourseResponseDTO
            {
                CourseId = e.Course!.CourseId,
                Title = e.Course.Title,
                Description = e.Course.Description,
                Price = e.Course.Price,
                ThumbnailUrl = e.Course.ThumbnailUrl,
                Status = e.Course.Status
            });
        }

        // ================= ASSIGNMENT SUBMISSION =================
        public string SubmitAssignment(SubmitAssignmentRequestDTO request, int studentUserId)
        {
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) return "Tài khoản không phải là Học viên!";

            var assignment = _repo.GetAssignmentById(request.AssignmentId);
            if (assignment == null) return "Không tìm thấy bài tập.";

            if (!_repo.IsStudentEnrolled(student.StudentId, assignment.CourseId ?? 0))
                return "Bạn chưa ghi danh khóa học này.";

            if (assignment.Deadline.HasValue && DateTime.Now > assignment.Deadline.Value)
                return "Đã quá hạn nộp bài.";

            var existingSubmission = _repo.GetSubmission(student.StudentId, request.AssignmentId);
            if (existingSubmission != null)
            {
                existingSubmission.FileUrl = request.FileUrl;
                existingSubmission.SubmittedDate = DateTime.Now;
                return _repo.UpdateSubmission(existingSubmission) ? "Success" : "Lỗi khi cập nhật bài nộp!";
            }

            var newSubmission = new Submission
            {
                AssignmentId = request.AssignmentId,
                StudentId = student.StudentId,
                FileUrl = request.FileUrl,
                SubmittedDate = DateTime.Now
            };

            return _repo.CreateSubmission(newSubmission) ? "Success" : "Lỗi khi nộp bài!";
        }

        public string SubmitQuiz(SubmitQuizRequestDTO request, int studentUserId)
        {
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) return "Tài khoản không hợp lệ.";

            var quiz = _repo.GetQuizById(request.QuizId);
            if (quiz == null) return "Không tìm thấy Quiz.";

            if (!_repo.IsStudentEnrolled(student.StudentId, quiz.CourseId ?? 0))
                return "Bạn chưa đăng ký khóa học này.";

            var questions = _repo.GetQuizQuestions(request.QuizId);

            // Đổi từ float sang double để khớp với kiểu dữ liệu trong Entity
            double totalScore = 0;

            foreach (var answer in request.Answers)
            {
                var question = questions.FirstOrDefault(q => q.QuestionId == answer.QuestionId);
                if (question != null && !string.IsNullOrEmpty(question.CorrectAnswer) &&
                    question.CorrectAnswer.Equals(answer.SelectedOption, StringComparison.OrdinalIgnoreCase))
                {
                    totalScore += question.Points ?? 1.0;
                }
            }

            var quizResult = new QuizResult
            {
                QuizId = quiz.QuizId,
                StudentId = student.StudentId,
                Score = totalScore,
                DateTaken = DateTime.Now
                // Đã xóa thuộc tính Status ở đây vì Model không có
            };

            // Tính toán trạng thái Pass/Fail chỉ để hiển thị ra thông báo (không lưu DB)
            string resultStatus = (quiz.PassingScore.HasValue && totalScore >= quiz.PassingScore.Value) ? "Đạt" : "Không đạt";

            return _repo.SaveQuizResult(quizResult) ? $"Điểm của bạn: {totalScore} ({resultStatus})" : "Lỗi khi lưu kết quả.";
        }

        public string UpdateProgress(UpdateProgressRequestDTO request, int studentUserId)
        {
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) return "Tài khoản không hợp lệ.";

            var enrollment = _repo.GetEnrollment(student.StudentId, request.CourseId);
            if (enrollment == null) return "Bạn chưa ghi danh khóa học này.";

            enrollment.Progress = request.ProgressPercentage;

            // Nếu tiến độ >= 100%, có thể đổi trạng thái thành "Completed" (tùy logic của bạn)
            if (enrollment.Progress >= 100) enrollment.Status = "Completed";

            return _repo.UpdateEnrollment(enrollment) ? "Success" : "Lỗi cập nhật tiến độ.";
        }

        public IEnumerable<QuizQuestionResponseDTO>? GetQuizQuestions(int quizId, int studentUserId)
        {
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            var quiz = _repo.GetQuizById(quizId);
            if (student == null || quiz == null || !_repo.IsStudentEnrolled(student.StudentId, quiz.CourseId ?? 0))
                return null;

            var questions = _repo.GetQuizQuestions(quizId);
            return questions.Select(q => new QuizQuestionResponseDTO
            {
                QuestionId = q.QuestionId,
                QuestionText = q.QuestionText,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                Points = q.Points ?? 1.0
            });
        }

        public IEnumerable<MaterialDTO>? GetLessonMaterials(int lessonId, int studentUserId)
        {
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) return null;

            var lesson = _context.Lessons.FirstOrDefault(l => l.LessonId == lessonId);
            if (lesson == null) return null;

            // Bảo mật: Học viên phải ghi danh mới được tải tài liệu
            if (!_repo.IsStudentEnrolled(student.StudentId, lesson.CourseId ?? 0))
                return null;

            var materials = _repo.GetMaterialsByLessonId(lessonId);

            return materials.Select(m => new MaterialDTO
            {
                MaterialId = m.MaterialId,
                FileName = m.FileName,
                FileUrl = m.FileUrl
            }).ToList();
        }

        public string AddComment(int lessonId, CreateCommentRequestDTO request, int studentUserId)
        {
            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            var lesson = _context.Lessons.FirstOrDefault(l => l.LessonId == lessonId);

            if (student == null || lesson == null) return "Dữ liệu không hợp lệ.";

            if (!_repo.IsStudentEnrolled(student.StudentId, lesson.CourseId ?? 0))
                return "Bạn phải ghi danh mới được bình luận.";

            var comment = new Comment
            {
                LessonId = lessonId,
                UserId = studentUserId, // Gắn ID của User đang đăng nhập
                Content = request.Content,
                CreatedAt = DateTime.Now
            };

            return _repo.AddComment(comment) ? "Success" : "Lỗi khi đăng bình luận.";
        }

        public CertificateResponseDTO? ClaimCertificate(int courseId, int studentUserId, out string errorMessage)
        {
            errorMessage = string.Empty;

            var student = _context.Students.Include(s => s.User).FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) { errorMessage = "Học viên không tồn tại."; return null; }

            var course = _repo.GetCourseById(courseId);
            if (course == null) { errorMessage = "Khóa học không tồn tại."; return null; }

            var enrollment = _repo.GetEnrollment(student.StudentId, courseId);
            if (enrollment == null) { errorMessage = "Bạn chưa ghi danh khóa học này."; return null; }

            // Logic cốt lõi: Phải đạt 100% tiến độ (hoặc trạng thái Completed) mới được cấp
            if (enrollment.Progress < 100 && enrollment.Status != "Completed")
            {
                errorMessage = "Bạn chưa hoàn thành 100% khóa học. Không thể nhận chứng chỉ.";
                return null;
            }

            // Kiểm tra xem đã cấp chứng chỉ chưa để tránh cấp trùng
            var existingCert = _repo.GetCertificate(student.StudentId, courseId);
            if (existingCert != null)
            {
                return new CertificateResponseDTO
                {
                    CertificateId = existingCert.CertificateId,
                    CourseId = courseId,
                    CourseTitle = course.Title,
                    StudentName = student.User?.FullName ?? "Unknown",
                    IssueDate = existingCert.IssueDate ?? DateTime.Now,
                    CertificateUrl = "https://yourdomain.com/certs/" + existingCert.CertificateId // Ví dụ tạo link
                };
            }

            // Nếu chưa có thì tạo mới
            var newCert = new Certificate
            {
                StudentId = student.StudentId,
                CourseId = courseId,
                IssueDate = DateTime.Now
            };

            if (!_repo.CreateCertificate(newCert))
            {
                errorMessage = "Lỗi hệ thống khi tạo chứng chỉ.";
                return null;
            }

            return new CertificateResponseDTO
            {
                CertificateId = newCert.CertificateId,
                CourseId = courseId,
                CourseTitle = course.Title,
                StudentName = student.User?.FullName ?? "Unknown",
                IssueDate = newCert.IssueDate ?? DateTime.Now,
                CertificateUrl = "https://yourdomain.com/certs/" + newCert.CertificateId
            };
        }

        public IEnumerable<CertificateResponseDTO> GetMyCertificates(int studentUserId)
        {
            var student = _context.Students.Include(s => s.User).FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) return new List<CertificateResponseDTO>();

            var certs = _repo.GetCertificatesByStudent(student.StudentId);

            return certs.Select(c => new CertificateResponseDTO
            {
                CertificateId = c.CertificateId,
                CourseId = c.CourseId ?? 0,
                CourseTitle = c.Course?.Title ?? "N/A",
                StudentName = student.User?.FullName ?? "Unknown",
                IssueDate = c.IssueDate ?? DateTime.Now,
                CertificateUrl = "https://yourdomain.com/certs/" + c.CertificateId
            }).ToList();
        }

        public FinalGradeResponseDTO? CalculateFinalGrade(int courseId, int studentUserId, out string errorMessage)
        {
            errorMessage = string.Empty;

            var student = _context.Students.FirstOrDefault(s => s.UserId == studentUserId);
            if (student == null) { errorMessage = "Học viên không tồn tại."; return null; }

            var enrollment = _repo.GetEnrollment(student.StudentId, courseId);
            if (enrollment == null) { errorMessage = "Bạn chưa đăng ký khóa học này."; return null; }

            // 1. Lấy toàn bộ bài tập và bài Quiz đã làm trong khóa học
            var submissions = _repo.GetSubmissionsByStudentAndCourse(student.StudentId, courseId);
            var quizResults = _repo.GetQuizResultsByStudentAndCourse(student.StudentId, courseId);

            // 2. Tính điểm trung bình Assignment (Chỉ tính những bài đã được giảng viên chấm điểm - có Grade)
            double avgAssignment = 0;
            var gradedSubmissions = submissions.Where(s => s.Grade.HasValue).ToList();
            if (gradedSubmissions.Any())
            {
                avgAssignment = gradedSubmissions.Average(s => s.Grade.Value);
            }

            // 3. Tính điểm trung bình Quiz
            double avgQuiz = 0;
            if (quizResults.Any())
            {
                // Giả sử Score lưu theo dạng double, nếu null thì coi như 0
                avgQuiz = quizResults.Average(q => q.Score ?? 0);
            }

            // 4. Áp dụng công thức: FinalGrade = (AvgAssignment * 30%) + (AvgQuiz * 70%)
            double finalGrade = (avgAssignment * 0.3) + (avgQuiz * 0.7);
            finalGrade = Math.Round(finalGrade, 2); // Làm tròn 2 chữ số thập phân

            // 5. Cập nhật vào bảng Enrollment theo đúng thiết kế
            enrollment.FinalGrade = finalGrade;

            // Nếu FinalGrade >= 5 thì cập nhật Status là Completed
            if (finalGrade >= 5)
            {
                enrollment.Status = "Completed";
                enrollment.Progress = 100; // Cập nhật luôn tiến độ lên 100%
            }

            // 6. Lưu xuống Database
            if (!_repo.UpdateEnrollment(enrollment))
            {
                errorMessage = "Lỗi hệ thống khi lưu điểm vào Database.";
                return null;
            }

            return new FinalGradeResponseDTO
            {
                AvgAssignment = Math.Round(avgAssignment, 2),
                AvgQuiz = Math.Round(avgQuiz, 2),
                FinalGrade = finalGrade,
                Status = enrollment.Status
            };
        }
    }
}