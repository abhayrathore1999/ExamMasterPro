using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using ExamMasterPro.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamMasterPro.Controllers
{
    public class SubjectController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SubjectController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var subjects = _context.Subjects
                .Include(s => s.Course)
                .ToList();
            return View(subjects);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Subject subject)
        {
            ModelState.Remove("Course");
            if (ModelState.IsValid)
            {
                _context.Subjects.Add(subject);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            return View(subject);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var subject = _context.Subjects.Find(id);
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            return View(subject);
        }

        [HttpPost]
        public IActionResult Edit(Subject subject)
        {
            ModelState.Remove("Course");
            if (ModelState.IsValid)
            {
                _context.Subjects.Update(subject);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            return View(subject);
        }

        [HttpPost]
        public IActionResult DeleteSelected(int[] selectedIds)
        {
            if (selectedIds != null && selectedIds.Length > 0)
            {
                var subjects = _context.Subjects
                    .Where(s => selectedIds.Contains(s.Id)).ToList();
                _context.Subjects.RemoveRange(subjects);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}