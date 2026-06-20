using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using ExamMasterPro.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace ExamMasterPro.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            GenerateCaptcha();
            return View();
        }

        [HttpPost]
        public IActionResult Index(LoginViewModel model, string CaptchaAnswer)
        {
            var correctAnswer = HttpContext.Session.GetString("CaptchaAnswer");

            if (CaptchaAnswer != correctAnswer)
            {
                GenerateCaptcha();
                ViewBag.Error = "Incorrect CAPTCHA. Please try again.";
                return View();
            }

            var user = _context.AdminUsers.FirstOrDefault(x =>
                x.UserName == model.UserName &&
                x.Password == model.Password &&
                x.IsActive == true);

            if (user != null)
            {
                HttpContext.Session.SetString("UserName", user.UserName);
                HttpContext.Session.SetString("Role", user.Role);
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
            HttpContext.Session.SetString("CaptchaAnswer", (a + b).ToString());
            ViewBag.CaptchaQuestion = $"{a} + {b} = ?";
        }

        public IActionResult Dashboard()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
                return RedirectToAction("Index");

            ViewBag.UserName = userName;
            ViewBag.TotalCourses = _context.Courses.Count();
            ViewBag.TotalUsers = _context.StudentUsers.Count();
            ViewBag.TotalQuestions = _context.Questions.Count();
            ViewBag.TotalTests = _context.MockTests.Count();

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}