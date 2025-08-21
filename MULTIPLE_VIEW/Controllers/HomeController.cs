using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MULTIPLE_VIEW.Models;

namespace MULTIPLE_VIEW.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            List<Student> students = new List<Student>
            {
                new Student { Id = 1, Name = "John Doe", Gender="Male", Standard = 10 },
                new Student { Id = 2, Name = "Jane Smith",Gender="Female", Standard= 12 },
                new Student { Id = 3, Name = "Sam Brown", Gender="Male", Standard = 11 },
                new Student { Id = 4, Name = "Lisa White", Gender="Female", Standard= 9 }
            };
            List<Teacher> teachers = new List<Teacher>
            {
                new Teacher { Id = 1, Name = "Mr. Smith", Qualification = "M.Sc.", Salary = 50000 },
                new Teacher { Id = 2, Name = "Ms. Johnson", Qualification = "Ph.D.", Salary = 60000 },
                new Teacher { Id = 3, Name = "Dr. Brown", Qualification = "M.A.", Salary = 55000 }
            };
            SchoolViewModel svm = new SchoolViewModel()
            {
                myStudents = students,
                myTeachers = teachers
            };
            return View(svm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
