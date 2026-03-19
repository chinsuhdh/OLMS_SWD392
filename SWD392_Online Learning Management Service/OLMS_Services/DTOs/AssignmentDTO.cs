using System;

namespace OLMS_Services.DTOs
{
    public class CreateAssignmentRequestDTO
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
    }

    public class SubmitAssignmentRequestDTO
    {
        public int AssignmentId { get; set; }
        public string FileUrl { get; set; } = null!;
    }

    public class GradeSubmissionRequestDTO
    {
        public float Grade { get; set; }
        public string? InstructorFeedback { get; set; }
    }
}