using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using ExamMasterPro.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamMasterPro.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var users = _context.StudentUsers.ToList();
            return View(users);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(StudentUser user, int[] SelectedCourseIds)
        {
            if (ModelState.IsValid)
            {
                _context.StudentUsers.Add(user);
                _context.SaveChanges();

                foreach (var courseId in SelectedCourseIds)
                {
                    _context.StudentCourseAccesses.Add(new StudentCourseAccess
                    {
                        StudentUserId = user.Id,
                        CourseId = courseId
                    });
                }
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            return View(user);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _context.StudentUsers.Find(id);
            var selectedCourses = _context.StudentCourseAccesses
                .Where(s => s.StudentUserId == id)
                .Select(s => s.CourseId).ToList();
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.SelectedCourses = selectedCourses;
            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(StudentUser user, int[] SelectedCourseIds)
        {
            if (ModelState.IsValid)
            {
                _context.StudentUsers.Update(user);

                var existing = _context.StudentCourseAccesses
                    .Where(s => s.StudentUserId == user.Id).ToList();
                _context.StudentCourseAccesses.RemoveRange(existing);

                foreach (var courseId in SelectedCourseIds)
                {
                    _context.StudentCourseAccesses.Add(new StudentCourseAccess
                    {
                        StudentUserId = user.Id,
                        CourseId = courseId
                    });
                }
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            return View(user);
        }

        [HttpPost]
        public IActionResult DeleteSelected(int[] selectedIds)
        {
            if (selectedIds != null && selectedIds.Length > 0)
            {
                var users = _context.StudentUsers
                    .Where(u => selectedIds.Contains(u.Id)).ToList();
                _context.StudentUsers.RemoveRange(users);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}