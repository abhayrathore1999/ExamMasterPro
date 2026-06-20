using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using ExamMasterPro.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamMasterPro.Controllers
{
    public class StudentPortalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentPortalController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            GenerateCaptcha();
            return View();
        }

        [HttpPost]
        public IActionResult Login(string UserName, string Password, string CaptchaAnswer)
        {
            var correctAnswer = HttpContext.Session.GetString("StudentCaptchaAnswer");

            if (CaptchaAnswer != correctAnswer)
            {
                GenerateCaptcha();
                ViewBag.Error = "Incorrect CAPTCHA. Please try again.";
                return View();
            }

            var student = _context.StudentUsers.FirstOrDefault(s =>
                s.UserName == UserName &&
                s.Password == Password &&
                s.IsActive == true);

            if (student != null)
            {
                HttpContext.Session.SetString("StudentId", student.Id.ToString());
                HttpContext.Session.SetString("StudentName", student.FullName);
                return RedirectToAction("Dashboard");
            }

            GenerateCaptcha();
            ViewBag.Error = "Invalid Username or Password";
            return View();
        }

        private void GenerateCaptcha()
        {
            var rnd = new Random();
            int a = rnd.Next(1, 20);
            int b = rnd.Next(1, 20);
            HttpContext.Session.SetString("StudentCaptchaAnswer", (a + b).ToString());
            ViewBag.CaptchaQuestion = $"{a} + {b} = ?";
        }

        public IActionResult Dashboard()
        {
            var studentId = HttpContext.Session.GetString("StudentId");
            if (string.IsNullOrEmpty(studentId))
                return RedirectToAction("Login");

            int id = int.Parse(studentId);

            var courseIds = _context.StudentCourseAccesses
                .Where(s => s.StudentUserId == id)
                .Select(s => s.CourseId).ToList();

            var tests = _context.MockTests
                .Include(m => m.Course)
                .Where(m => courseIds.Contains(m.CourseId) && m.IsActive)
                .ToList();

            var results = _context.TestResults
                .Include(r => r.MockTest)
                .Where(r => r.StudentUserId == id)
                .OrderByDescending(r => r.AttemptedDate)
                .ToList();

            ViewBag.StudentName = HttpContext.Session.GetString("StudentName");
            ViewBag.Tests = tests;
            ViewBag.Results = results;

            return View();
        }

        public IActionResult StartTest(int id)
        {
            var studentId = HttpContext.Session.GetString("StudentId");
            if (string.IsNullOrEmpty(studentId))
                return RedirectToAction("Login");

            var test = _context.MockTests
                .Include(m => m.Course)
                .Include(m => m.MockTestSubjects)
                .FirstOrDefault(m => m.Id == id);

            if (test == null) return RedirectToAction("Dashboard");

            var subjectIds = test.MockTestSubjects.Select(ms => ms.SubjectId).ToList();

            var questions = _context.Questions
                .Where(q => q.CourseId == test.CourseId &&
                            subjectIds.Contains(q.SubjectId))
                .OrderBy(q => Guid.NewGuid())
                .Take(test.TotalQuestions)
                .ToList();

            ViewBag.Test = test;
            ViewBag.TimerMinutes = test.TimerMinutes;
            return View(questions);
        }

        [HttpPost]
        public IActionResult SubmitTest(int testId, IFormCollection form)
        {
            var studentId = HttpContext.Session.GetString("StudentId");
            if (string.IsNullOrEmpty(studentId))
                return RedirectToAction("Login");

            int sid = int.Parse(studentId);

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

            var result = new TestResult
            {
                StudentUserId = sid,
                MockTestId = testId,
                TotalQuestions = questions.Count,
                Correct = correct,
                Wrong = wrong,
                Skipped = skipped,
                Score = $"{correct}/{questions.Count}",
                AttemptedDate = DateTime.Now
            };

            _context.TestResults.Add(result);
            _context.SaveChanges();

            ViewBag.TestName = test.TestName;
            ViewBag.Total = questions.Count;
            ViewBag.Correct = correct;
            ViewBag.Wrong = wrong;
            ViewBag.Skipped = skipped;
            ViewBag.Score = $"{correct}/{questions.Count}";
            ViewBag.ResultDetails = resultDetails;

            return View("Result");
        }

        public IActionResult Profile()
        {
            var studentId = HttpContext.Session.GetString("StudentId");
            if (string.IsNullOrEmpty(studentId))
                return RedirectToAction("Login");

            int id = int.Parse(studentId);
            var student = _context.StudentUsers.Find(id);
            return View(student);
        }

        [HttpPost]
        public IActionResult UpdateProfile(int Id, string FullName, string CurrentPassword, string NewPassword)
        {
            var student = _context.StudentUsers.Find(Id);

            if (student == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Profile");
            }

            student.FullName = FullName;

            if (!string.IsNullOrEmpty(NewPassword))
            {
                if (student.Password != CurrentPassword)
                {
                    TempData["Error"] = "Current Password is incorrect.";
                    return RedirectToAction("Profile");
                }
                student.Password = NewPassword;
            }

            _context.SaveChanges();
            HttpContext.Session.SetString("StudentName", student.FullName);
            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction("Profile");
        }

        public IActionResult Analytics()
        {
            var studentId = HttpContext.Session.GetString("StudentId");
            if (string.IsNullOrEmpty(studentId))
                return RedirectToAction("Login");

            int id = int.Parse(studentId);

            var results = _context.TestResults
                .Include(r => r.MockTest)
                .Where(r => r.StudentUserId == id)
                .OrderBy(r => r.AttemptedDate)
                .ToList();

            ViewBag.StudentName = HttpContext.Session.GetString("StudentName");
            ViewBag.Results = results;
            return View();
        }

        [HttpPost]
        public IActionResult Analytics(DateTime FromDate, DateTime ToDate)
        {
            var studentId = HttpContext.Session.GetString("StudentId");
            if (string.IsNullOrEmpty(studentId))
                return RedirectToAction("Login");

            int id = int.Parse(studentId);

            var results = _context.TestResults
                .Include(r => r.MockTest)
                .Where(r => r.StudentUserId == id &&
                            r.AttemptedDate >= FromDate &&
                            r.AttemptedDate <= ToDate.AddDays(1))
                .OrderBy(r => r.AttemptedDate)
                .ToList();

            ViewBag.StudentName = HttpContext.Session.GetString("StudentName");
            ViewBag.Results = results;
            ViewBag.FromDate = FromDate.ToString("yyyy-MM-dd");
            ViewBag.ToDate = ToDate.ToString("yyyy-MM-dd");
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("StudentId");
            HttpContext.Session.Remove("StudentName");
            return RedirectToAction("Login");
        }
    }
}