using OLMS_Entities.Models;

namespace OLMS_Prepositories
{
    public interface IUserRepository
    {
        User? GetUserByEmail(string email);
        User? GetUserByEmailAndPassword(string email, string password);
        bool CreateStudentAccount(User newUser, Student newStudent);

        User? GetUserById(int userId);
        bool UpdateUser(User user);
        bool CreateInstructorAccount(User newUser, Instructor newInstructor);
    }
}