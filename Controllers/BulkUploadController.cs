using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using ExamMasterPro.Models;
using OfficeOpenXml;

namespace ExamMasterPro.Controllers
{
    public class BulkUploadController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BulkUploadController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Preview(IFormFile excelFile, int CourseId, int SubjectId)
        {
            if (excelFile == null || excelFile.Length == 0)
            {
                TempData["Error"] = "Please select an Excel file.";
                return RedirectToAction("Index");
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var previewList = new List<BulkQuestionPreview>();
            var existingQuestions = _context.Questions
                .Select(q => q.QuestionText.ToLower().Trim())
                .ToList();

            using (var stream = new MemoryStream())
            {
                excelFile.CopyTo(stream);
                using (var package = new ExcelPackage(stream))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        var questionText = worksheet.Cells[row, 1].Text.Trim();
                        if (string.IsNullOrEmpty(questionText)) continue;

                        bool isDuplicate = existingQuestions
                            .Contains(questionText.ToLower());

                        previewList.Add(new BulkQuestionPreview
                        {
                            QuestionText = questionText,
                            OptionA = worksheet.Cells[row, 2].Text.Trim(),
                            OptionB = worksheet.Cells[row, 3].Text.Trim(),
                            OptionC = worksheet.Cells[row, 4].Text.Trim(),
                            OptionD = worksheet.Cells[row, 5].Text.Trim(),
                            CorrectAnswer = worksheet.Cells[row, 6].Text.Trim(),
                            Explanation = worksheet.Cells[row, 7].Text.Trim(),
                            IsDuplicate = isDuplicate
                        });
                    }
                }
            }

            HttpContext.Session.SetString("PreviewData",
                System.Text.Json.JsonSerializer.Serialize(previewList));

            ViewBag.Courses = _context.Courses.Where(c => c.IsActive).ToList();
            ViewBag.Subjects = _context.Subjects.Where(s => s.IsActive).ToList();
            ViewBag.PreviewList = previewList;
            ViewBag.CourseId = CourseId;
            ViewBag.SubjectId = SubjectId;

            return View("Index");
        }

        [HttpPost]
        public IActionResult ConfirmUpload(int CourseId, int SubjectId)
        {
            var json = HttpContext.Session.GetString("PreviewData");
            if (string.IsNullOrEmpty(json))
            {
                TempData["Error"] = "Session expired. Please upload again.";
                return RedirectToAction("Index");
            }

            var previewList = System.Text.Json.JsonSerializer
                .Deserialize<List<BulkQuestionPreview>>(json);

            if (previewList == null)
            {
                TempData["Error"] = "No data found. Please upload again.";
                return RedirectToAction("Index");
            }

            var questions = previewList
                .Where(p => !p.IsDuplicate)
                .Select(p => new Question
                {
                    QuestionText = p.QuestionText,
                    OptionA = p.OptionA,
                    OptionB = p.OptionB,
                    OptionC = p.OptionC,
                    OptionD = p.OptionD,
                    CorrectAnswer = p.CorrectAnswer,
                    Explanation = p.Explanation,
                    CourseId = CourseId,
                    SubjectId = SubjectId,
                    CreatedDate = DateTime.Now
                }).ToList();

            _context.Questions.AddRange(questions);
            _context.SaveChanges();

            HttpContext.Session.Remove("PreviewData");
            TempData["Success"] = $"{questions.Count} questions uploaded successfully. Duplicates skipped.";
            return RedirectToAction("Index");
        }
    }
}