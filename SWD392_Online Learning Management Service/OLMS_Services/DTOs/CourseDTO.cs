namespace OLMS_Services.DTOs
{
    public class CourseResponseDTO
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public double? Price { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? Status { get; set; }
    }

    public class CreateCourseRequestDTO
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public double Price { get; set; }
        public int? CategoryId { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? EnrollmentKey { get; set; }
    }

    public class UpdateCourseRequestDTO
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public double Price { get; set; }
        public int? CategoryId { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? EnrollmentKey { get; set; }
        public string Status { get; set; } = null!;
    }

    public class CreateLessonRequestDTO
    {
        public string Title { get; set; } = null!;
        public string? Content { get; set; }
        public string? VideoUrl { get; set; }
    }

    public class UpdateLessonRequestDTO
    {
        public string Title { get; set; } = null!;
        public string? Content { get; set; }
        public string? VideoUrl { get; set; }
    }

    public class EnrollCourseRequestDTO
    {
        public int CourseId { get; set; }
        public string? EnrollmentKey { get; set; }
    }

    public class UpdateCourseStatusRequestDTO
    {
        public string Status { get; set; } = null!;
    }

    public class EnrolledStudentResponseDTO
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? StudentCode { get; set; }
        public DateTime? EnrollDate { get; set; }
        public double? Progress { get; set; }
    }
}