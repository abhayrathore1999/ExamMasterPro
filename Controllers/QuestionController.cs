using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using ExamMasterPro.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamMasterPro.Controllers
{
    public class QuestionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public QuestionController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index(int? CourseId, int? SubjectId, DateTime? FromDate, DateTime? ToDate, int page = 1)
        {
            int pageSize = 20;

            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            ViewBag.SelectedCourse = CourseId;
            ViewBag.SelectedSubject = SubjectId;
            ViewBag.FromDate = FromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = ToDate?.ToString("yyyy-MM-dd");

            // Agar kuch bhi select nahi kiya to empty list
            if (CourseId == null && SubjectId == null && FromDate == null && ToDate == null)
            {
                ViewBag.Total = 0;
                ViewBag.Page = page;
                ViewBag.TotalPages = 0;
                return View(new List<Question>());
            }

            var query = _context.Questions
                .Include(q => q.Course)
                .Include(q => q.Subject)
                .AsQueryable();

            if (CourseId.HasValue)
                query = query.Where(q => q.CourseId == CourseId);

            if (SubjectId.HasValue)
                query = query.Where(q => q.SubjectId == SubjectId);

            if (FromDate.HasValue)
                query = query.Where(q => q.CreatedDate >= FromDate);

            if (ToDate.HasValue)
                query = query.Where(q => q.CreatedDate <= ToDate.Value.AddDays(1));

            int total = query.Count();
            int totalPages = (int)Math.Ceiling((double)total / pageSize);

            var questions = query
                .OrderByDescending(q => q.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;

            return View(questions);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Question question,
            IFormFile? QuestionImage,
            IFormFile? OptionAImage,
            IFormFile? OptionBImage,
            IFormFile? OptionCImage,
            IFormFile? OptionDImage)
        {
            ModelState.Remove("Course");
            ModelState.Remove("Subject");

            if (ModelState.IsValid)
            {
                question.QuestionImageUrl = SaveImage(QuestionImage);
                question.OptionAImageUrl = SaveImage(OptionAImage);
                question.OptionBImageUrl = SaveImage(OptionBImage);
                question.OptionCImageUrl = SaveImage(OptionCImage);
                question.OptionDImageUrl = SaveImage(OptionDImage);

                _context.Questions.Add(question);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            return View(question);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var question = _context.Questions.Find(id);
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            return View(question);
        }

        [HttpPost]
        public IActionResult Edit(Question question,
            IFormFile? QuestionImage,
            IFormFile? OptionAImage,
            IFormFile? OptionBImage,
            IFormFile? OptionCImage,
            IFormFile? OptionDImage)
        {
            ModelState.Remove("Course");
            ModelState.Remove("Subject");

            if (ModelState.IsValid)
            {
                var existing = _context.Questions.Find(question.Id);

                existing.QuestionText = question.QuestionText;
                existing.OptionA = question.OptionA;
                existing.OptionB = question.OptionB;
                existing.OptionC = question.OptionC;
                existing.OptionD = question.OptionD;
                existing.CorrectAnswer = question.CorrectAnswer;
                existing.Explanation = question.Explanation;
                existing.CourseId = question.CourseId;
                existing.SubjectId = question.SubjectId;

                if (QuestionImage != null)
                    existing.QuestionImageUrl = SaveImage(QuestionImage);
                if (OptionAImage != null)
                    existing.OptionAImageUrl = SaveImage(OptionAImage);
                if (OptionBImage != null)
                    existing.OptionBImageUrl = SaveImage(OptionBImage);
                if (OptionCImage != null)
                    existing.OptionCImageUrl = SaveImage(OptionCImage);
                if (OptionDImage != null)
                    existing.OptionDImageUrl = SaveImage(OptionDImage);

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            return View(question);
        }

        [HttpPost]
        public IActionResult DeleteSelected(int[] selectedIds)
        {
            if (selectedIds != null && selectedIds.Length > 0)
            {
                var questions = _context.Questions
                    .Where(q => selectedIds.Contains(q.Id)).ToList();
                _context.Questions.RemoveRange(questions);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        private string? SaveImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "questions");
            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return "/uploads/questions/" + uniqueFileName;
        }
    }
}