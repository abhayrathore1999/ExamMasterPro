using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using Microsoft.EntityFrameworkCore;

namespace ExamMasterPro.Controllers
{
    public class ResultController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResultController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var results = _context.TestResults
                .Include(r => r.StudentUser)
                .Include(r => r.MockTest)
                .OrderByDescending(r => r.AttemptedDate)
                .ToList();

            return View(results);
        }
    }
}