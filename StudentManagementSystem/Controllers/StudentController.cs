using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        public static List<Student> _students = new List<Student>();
        private static int _nextId = 1;
        public IActionResult Index()
        {
            return View(_students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }
            student.StudentId = _nextId++;
            _students.Add(student);

            return RedirectToAction(nameof(Index));
        }
    }
}
