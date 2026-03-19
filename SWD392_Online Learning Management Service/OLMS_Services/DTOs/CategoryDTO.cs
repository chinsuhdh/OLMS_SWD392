using System;

namespace OLMS_Services.DTOs
{
    // --- CATEGORY DTO ---
    public class CategoryDTO
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string? Description { get; set; }
    }

    // --- STUDENT PROGRESS DTO ---
    public class UpdateProgressRequestDTO
    {
        public int CourseId { get; set; }
        public double ProgressPercentage { get; set; } // Ví dụ: 50.5 (%)
    }

    // --- USER PROFILE DTO ---
    public class UpdateProfileRequestDTO
    {
        public string FullName { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
    }
}