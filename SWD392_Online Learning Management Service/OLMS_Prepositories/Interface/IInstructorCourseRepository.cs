using System;
using System.Collections.Generic;
using OLMS_Entities.Models;

namespace OLMS_Prepositories.Interface
{
    public interface IInstructorCourseRepository
    {
        // Course
        bool CreateCourse(Course newCourse);
        bool UpdateCourse(Course course);
        bool DeleteCourse(Course course);
        Course? GetCourseById(int courseId);
        IEnumerable<Course> GetCoursesByInstructor(int instructorId);

        // Assignment & Submission (Được gộp vào)
        bool CreateAssignment(Assignment assignment);
        Submission? GetSubmissionById(int submissionId);
        Assignment? GetAssignmentById(int assignmentId);
        bool UpdateSubmission(Submission submission);

        bool CreateQuiz(Quiz quiz, List<Question> questions);


        bool CreateMaterial(Material material);
        bool DeleteMaterial(Material material);
        Material? GetMaterialById(int materialId);

        bool AddComment(Comment comment);
    }
}