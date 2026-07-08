using Microsoft.AspNetCore.Mvc;
using SchoolStudentInfo.Models;

namespace SchoolStudentInfo.Interfaces
{
    public interface IStudentInterface
    {
        int SaveStudentDetails(Student student);
        List<Student> GetAll(Student student);
       // object GetAll(Func<IActionResult> student);
    }
}
