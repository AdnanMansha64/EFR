
using Microsoft.AspNetCore.Mvc;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService studentService;
        private readonly ILogger<StudentController> _logger;

        public StudentController(
            IStudentService studentService,
            ILogger<StudentController> logger)
        {
            this.studentService = studentService;
            _logger = logger;
        }

        // GET: /Student
        public async Task<IActionResult> Index()
        {
            var students = await studentService.GetAllStudents();

            return View("Index", students);
        }

        // GET: /Student/Details/1
        public async Task<IActionResult> Details(int id)
        {
            var student = await studentService.GetStudentById(id);

            if (student == null)
                return NotFound();

            return View("Details", student);
        }

        // GET: /Student/Create
        public IActionResult Create()
        {
            return View("Create");
        }

        // POST: /Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid)
                return View("Create", student);

            try
            {
                await studentService.AddStudent(student);

                _logger.LogInformation(
                    "Student {Name} created successfully.", student.Name);

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View("Create", student);
            }
        }

        // GET: /Student/Edit/1
        public async Task<IActionResult> Edit(int id)
        {
            var student = await studentService.GetStudentById(id);

            if (student == null)
                return NotFound();

            return View("Edit", student);
        }

        // POST: /Student/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View("Edit", student);

            try
            {
                var existingStudent =
                    await studentService.GetStudentById(id);

                if (existingStudent == null)
                    return NotFound();

                await studentService.UpdateStudent(student);

                _logger.LogInformation(
                    "Student {Id} updated successfully.", id);

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View("Edit", student);
            }
        }

        // GET: /Student/Delete/1
        public async Task<IActionResult> Delete(int id)
        {
            var student = await studentService.GetStudentById(id);

            if (student == null)
                return NotFound();

            return View("Delete", student);
        }

        // POST: /Student/Delete/1
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await studentService.GetStudentById(id);

            if (student == null)
                return NotFound();

            await studentService.DeleteStudent(id);

            _logger.LogInformation(
                "Student {Id} deleted successfully.", id);

            return RedirectToAction(nameof(Index));
        }
    }
}
