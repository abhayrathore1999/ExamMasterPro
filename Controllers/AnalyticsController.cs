using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using Microsoft.EntityFrameworkCore;

namespace ExamMasterPro.Controllers
{
    public class AnalyticsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnalyticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var results = _context.TestResults
                .Include(r => r.StudentUser)
                .Include(r => r.MockTest)
                .ToList();

            // Per Test Average Score
            var testLabels = results
                .GroupBy(r => r.MockTest.TestName)
                .Select(g => g.Key).ToList();

            var testAvgScores = results
                .GroupBy(r => r.MockTest.TestName)
                .Select(g => Math.Round(g.Average(r => r.Correct), 1)).ToList();

            // Per Student Total Correct
            var studentLabels = results
                .GroupBy(r => r.StudentUser.FullName)
                .Select(g => g.Key).ToList();

            var studentScores = results
                .GroupBy(r => r.StudentUser.FullName)
                .Select(g => g.Sum(r => r.Correct)).ToList();

            // Correct vs Wrong vs Skipped Overall
            int totalCorrect = results.Sum(r => r.Correct);
            int totalWrong = results.Sum(r => r.Wrong);
            int totalSkipped = results.Sum(r => r.Skipped);

            ViewBag.TestLabels = Newtonsoft.Json.JsonConvert.SerializeObject(testLabels);
            ViewBag.TestAvgScores = Newtonsoft.Json.JsonConvert.SerializeObject(testAvgScores);
            ViewBag.StudentLabels = Newtonsoft.Json.JsonConvert.SerializeObject(studentLabels);
            ViewBag.StudentScores = Newtonsoft.Json.JsonConvert.SerializeObject(studentScores);
            ViewBag.TotalCorrect = totalCorrect;
            ViewBag.TotalWrong = totalWrong;
            ViewBag.TotalSkipped = totalSkipped;

            return View();
        }
    }
}