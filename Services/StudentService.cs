using SchoolStudentInfo.Context;
using SchoolStudentInfo.Interfaces;
using SchoolStudentInfo.Models;

namespace SchoolStudentInfo.Services
{
    public class StudentService : IStudentInterface
    {
        private readonly StudentContext _context;

        public StudentService(StudentContext context)
        {
            _context = context;
        }

        public int SaveStudentDetails(Student student)
        {
            _context.StudentHeader.Add(student);
           return  _context.SaveChanges();
        }

        public List<Student> GetAll(Student student) 
        {
          return _context.StudentHeader.ToList();
           
        }
    }
}