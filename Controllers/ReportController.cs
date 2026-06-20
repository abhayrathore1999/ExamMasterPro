using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using Microsoft.EntityFrameworkCore;

namespace ExamMasterPro.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var results = _context.TestResults
                .Include(r => r.StudentUser)
                .Include(r => r.MockTest)
                .ThenInclude(m => m.Course)
                .OrderByDescending(r => r.AttemptedDate)
                .ToList();

            // Per Student Summary
            var studentSummary = results
                .GroupBy(r => r.StudentUser.FullName)
                .Select(g => new
                {
                    StudentName = g.Key,
                    TotalTests = g.Count(),
                    TotalCorrect = g.Sum(r => r.Correct),
                    TotalWrong = g.Sum(r => r.Wrong),
                    TotalSkipped = g.Sum(r => r.Skipped),
                    AverageScore = g.Average(r => r.Correct)
                }).ToList();

            // Per Test Summary
            var testSummary = results
                .GroupBy(r => r.MockTest.TestName)
                .Select(g => new
                {
                    TestName = g.Key,
                    TotalAttempts = g.Count(),
                    HighestScore = g.Max(r => r.Correct),
                    LowestScore = g.Min(r => r.Correct),
                    AverageScore = g.Average(r => r.Correct)
                }).ToList();

            ViewBag.StudentSummary = studentSummary;
            ViewBag.TestSummary = testSummary;
            ViewBag.TotalResults = results.Count;
            ViewBag.TotalStudents = results.Select(r => r.StudentUserId).Distinct().Count();
            ViewBag.TotalTests = results.Select(r => r.MockTestId).Distinct().Count();

            return View();
        }
    }
}