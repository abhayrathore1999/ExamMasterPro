using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using ExamMasterPro.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamMasterPro.Controllers
{
    public class MockTestController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MockTestController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var tests = _context.MockTests
                .Include(m => m.Course)
                .Include(m => m.MockTestSubjects)
                .ThenInclude(ms => ms.Subject)
                .ToList();
            return View(tests);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(MockTest test, int[] SelectedSubjectIds)
        {
            ModelState.Remove("Course");
            ModelState.Remove("MockTestSubjects");
            if (ModelState.IsValid)
            {
                _context.MockTests.Add(test);
                _context.SaveChanges();

                foreach (var subjectId in SelectedSubjectIds)
                {
                    _context.MockTestSubjects.Add(new MockTestSubject
                    {
                        MockTestId = test.Id,
                        SubjectId = subjectId
                    });
                }
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            return View(test);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var test = _context.MockTests
                .Include(m => m.MockTestSubjects)
                .FirstOrDefault(m => m.Id == id);
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            ViewBag.SelectedSubjects = test.MockTestSubjects.Select(ms => ms.SubjectId).ToList();
            return View(test);
        }

        [HttpPost]
        public IActionResult Edit(MockTest test, int[] SelectedSubjectIds)
        {
            ModelState.Remove("Course");
            ModelState.Remove("MockTestSubjects");
            if (ModelState.IsValid)
            {
                _context.MockTests.Update(test);

                var existing = _context.MockTestSubjects
                    .Where(ms => ms.MockTestId == test.Id).ToList();
                _context.MockTestSubjects.RemoveRange(existing);

                foreach (var subjectId in SelectedSubjectIds)
                {
                    _context.MockTestSubjects.Add(new MockTestSubject
                    {
                        MockTestId = test.Id,
                        SubjectId = subjectId
                    });
                }
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            return View(test);
        }

        [HttpPost]
        public IActionResult DeleteSelected(int[] selectedIds)
        {
            if (selectedIds != null && selectedIds.Length > 0)
            {
                var tests = _context.MockTests
                    .Where(m => selectedIds.Contains(m.Id)).ToList();
                _context.MockTests.RemoveRange(tests);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult StartTest(int id)
        {
            var test = _context.MockTests
                .Include(m => m.Course)
                .Include(m => m.MockTestSubjects)
                .FirstOrDefault(m => m.Id == id);

            if (test == null) return RedirectToAction("Index");

            var subjectIds = test.MockTestSubjects.Select(ms => ms.SubjectId).ToList();

            List<Question> questions;

            if (subjectIds.Any())
            {
                questions = _context.Questions
                    .Where(q => q.CourseId == test.CourseId &&
                                subjectIds.Contains(q.SubjectId))
                    .OrderBy(q => Guid.NewGuid())
                    .Take(test.TotalQuestions)
                    .ToList();
            }
            else
            {
                questions = _context.Questions
                    .Where(q => q.CourseId == test.CourseId)
                    .OrderBy(q => Guid.NewGuid())
                    .Take(test.TotalQuestions)
                    .ToList();
            }

            ViewBag.Test = test;
            ViewBag.TimerMinutes = test.TimerMinutes;
            return View(questions);
        }

        [HttpPost]
        public IActionResult SubmitTest(int testId, IFormCollection form)
        {
            var test = _context.MockTests
                .Include(m => m.MockTestSubjects)
                .FirstOrDefault(m => m.Id == testId);

            var subjectIds = test.MockTestSubjects.Select(ms => ms.SubjectId).ToList();

            var questions = _context.Questions
    .Include(q => q.Subject)
    .Where(q => q.CourseId == test.CourseId &&
                subjectIds.Contains(q.SubjectId))
    .OrderBy(q => Guid.NewGuid())
    .Take(test.TotalQuestions)
    .ToList();

            int correct = 0;
            int wrong = 0;
            int skipped = 0;

            var resultDetails = new List<dynamic>();

            foreach (var question in questions)
            {
                var selected = form[$"answer_{question.Id}"].ToString();
                string status;

                if (string.IsNullOrEmpty(selected))
                {
                    skipped++;
                    status = "Skipped";
                }
                else if (selected == question.CorrectAnswer)
                {
                    correct++;
                    status = "Correct";
                }
                else
                {
                    wrong++;
                    status = "Wrong";
                }

                resultDetails.Add(new
                {
                    question.QuestionText,
                    question.OptionA,
                    question.OptionB,
                    question.OptionC,
                    question.OptionD,
                    question.CorrectAnswer,
                    question.Explanation,
                    SelectedAnswer = selected,
                    Status = status
                });
            }

            ViewBag.TestName = test.TestName;
            ViewBag.Total = questions.Count;
            ViewBag.Correct = correct;
            ViewBag.Wrong = wrong;
            ViewBag.Skipped = skipped;
            ViewBag.Score = $"{correct}/{questions.Count}";
            ViewBag.ResultDetails = resultDetails;

            return View("Result");
        }
    }
}