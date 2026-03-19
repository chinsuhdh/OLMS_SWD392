using OLMS_Entities.Models;

namespace OLMS_Prepositories
{
    public class UserRepository : IUserRepository
    {
        private readonly OLMSContext _context;

        public UserRepository(OLMSContext context)
        {
            _context = context;
        }

        public User? GetUserByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }

        public User? GetUserByEmailAndPassword(string email, string password)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        public bool CreateStudentAccount(User newUser, Student newStudent)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _context.Users.Add(newUser);
                _context.SaveChanges();

                newStudent.UserId = newUser.UserId;
                _context.Students.Add(newStudent);
                _context.SaveChanges();

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public User? GetUserById(int userId) => _context.Users.FirstOrDefault(u => u.UserId == userId);

        public bool UpdateUser(User user)
        {
            try { _context.Users.Update(user); _context.SaveChanges(); return true; }
            catch { return false; }
        }

        public bool CreateInstructorAccount(User newUser, Instructor newInstructor)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _context.Users.Add(newUser);
                _context.SaveChanges();

                newInstructor.UserId = newUser.UserId;
                _context.Instructors.Add(newInstructor);
                _context.SaveChanges();

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }
    }
}