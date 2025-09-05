using Microsoft.AspNetCore.Mvc;
using StudentApp.Models;
using StudentApp.Services;
using StudentApp.Validation;

namespace StudentApp.Controllers
{
    public class StudentsController : Controller
    {
        private readonly StudentService _service;
        private const int PageSize = 50;

        public StudentsController()
        {
            _service = new StudentService();
        }

        public IActionResult Index(int page = 1)
        {
            var students = _service.GetPaged(page, PageSize);
            ViewBag.Total = _service.Count();
            ViewBag.Page = page;
            ViewBag.PageSize = PageSize;
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Student());
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (Validator.IsEmpty(student.FirstName) || Validator.IsEmpty(student.LastName) || Validator.IsEmpty(student.Email))
                ModelState.AddModelError("", "Fields cannot be empty");
            if (!Validator.IsEmail(student.Email))
                ModelState.AddModelError("Email", "Invalid email");
            if (!Validator.IsPhone(student.Phone))
                ModelState.AddModelError("Phone", "Invalid phone");
            if (!ModelState.IsValid)
                return View(student);
            return RedirectToAction("Index");
        }
    }
}
