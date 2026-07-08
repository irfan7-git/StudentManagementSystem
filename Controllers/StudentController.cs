using Microsoft.AspNetCore.Mvc;
using SchoolStudentInfo.Interfaces;
using SchoolStudentInfo.Models;

namespace SchoolStudentInfo.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentInterface _studentService;

        public StudentController(IStudentInterface studentService)
        {
           _studentService = studentService;
        }

        [HttpPost]
        public IActionResult SaveName(string name)
        {
            Student student = new Student();
            student.StudentName = name;

            //_studentService.SaveStudentDetails(student);

            //return Json(new { message = "Saved Successfully" });

            int result = _studentService.SaveStudentDetails(student);
            

            return Json(new { message = "Saved", rows = result });
        }
        public IActionResult Student()
        {
            Student student = new Student();
            return View(_studentService.GetAll(student));
            //List<Student> data = _studentService.GetAll(student);
            //return View(data);
        }



        public IActionResult OpenForm()
        {
            return View("Form"); // Assumes form.cshtml is in Views/Home/
        }

    }
}