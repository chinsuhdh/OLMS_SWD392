using System;
using System.Collections.Generic;

namespace OLMS_Services.DTOs
{
    // --- QUIZ & QUESTION DTOs ---
    public class CreateQuestionDTO
    {
        public string QuestionText { get; set; } = null!;
        public string OptionA { get; set; } = null!;
        public string OptionB { get; set; } = null!;
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string CorrectAnswer { get; set; } = null!;
        public double Points { get; set; }
    }

    public class CreateQuizRequestDTO
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = null!;
        public int TimeLimitMinutes { get; set; }
        public double PassingScore { get; set; }
        public List<CreateQuestionDTO> Questions { get; set; } = new();
    }

    public class SubmitQuizAnswerDTO
    {
        public int QuestionId { get; set; }
        public string SelectedOption { get; set; } = null!;
    }

    public class SubmitQuizRequestDTO
    {
        public int QuizId { get; set; }
        public List<SubmitQuizAnswerDTO> Answers { get; set; } = new();
    }

    // --- ADMIN & REPORT DTOs ---
    public class UserResponseDTO
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string Status { get; set; } = null!;
    }

    public class SystemReportDTO
    {
        public int TotalUsers { get; set; }
        public int TotalActiveCourses { get; set; }
        public int TotalEnrollments { get; set; }
    }


    // --- CHO ADMIN TẠO USER ---
    public class CreateUserRequestDTO
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!; // "Instructor", "Admin", "Student"
        public string? PhoneNumber { get; set; }
    }

    // --- CHO QUẢN LÝ PROFILE ---
    public class UserProfileResponseDTO
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = null!;
        public string? AvatarUrl { get; set; } // Nếu trong DB có
    }

    public class ChangePasswordRequestDTO
    {
        public string OldPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }

    // --- CHO COURSE DETAILS & SYLLABUS ---
    public class LessonDTO
    {
        public int LessonId { get; set; }
        public string Title { get; set; } = null!;
        // Không trả về VideoUrl/Content ở list để bảo mật
    }

    public class CourseDetailResponseDTO : CourseResponseDTO
    {
        public string InstructorName { get; set; } = null!;
        public List<LessonDTO> Syllabus { get; set; } = new();
    }

    public class LessonDetailResponseDTO
    {
        public int LessonId { get; set; }
        public string Title { get; set; } = null!;
        public string? Content { get; set; }
        public string? VideoUrl { get; set; }
    }

    // --- CHO GET QUIZ QUESTIONS ---
    public class QuizQuestionResponseDTO
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = null!;
        public string OptionA { get; set; } = null!;
        public string OptionB { get; set; } = null!;
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public double Points { get; set; }
        // Tuyệt đối không trả về CorrectAnswer
    }

    public class MaterialDTO
    {
        public int MaterialId { get; set; }
        public string FileName { get; set; } = null!;
        public string FileUrl { get; set; } = null!; // Link AWS S3, Cloudinary hoặc link tĩnh
    }

    public class CreateMaterialRequestDTO
    {
        public string Title { get; set; } = null!;
        public string FileUrl { get; set; } = null!;
    }

    public class CommentResponseDTO
    {
        public int CommentId { get; set; }
        public int LessonId { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Role { get; set; } = null!; // Để UI biết ai là Giảng viên, ai là Học viên
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCommentRequestDTO
    {
        public string Content { get; set; } = null!;
    }

    public class CertificateResponseDTO
    {
        public int CertificateId { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = null!;
        public string StudentName { get; set; } = null!;
        public DateTime IssueDate { get; set; }
        public string CertificateUrl { get; set; } = null!; // Link tải PDF nếu có, hoặc để UI tự render
    }

    public class FinalGradeResponseDTO
    {
        public double AvgAssignment { get; set; }
        public double AvgQuiz { get; set; }
        public double FinalGrade { get; set; }
        public string Status { get; set; } = null!;
    }

}