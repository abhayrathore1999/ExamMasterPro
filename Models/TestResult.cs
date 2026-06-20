using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamMasterPro.Models
{
    public class TestResult
    {
        [Key]
        public int Id { get; set; }

        public int StudentUserId { get; set; }

        [ForeignKey("StudentUserId")]
        public StudentUser? StudentUser { get; set; }

        public int MockTestId { get; set; }

        [ForeignKey("MockTestId")]
        public MockTest? MockTest { get; set; }

        public int TotalQuestions { get; set; }
        public int Correct { get; set; }
        public int Wrong { get; set; }
        public int Skipped { get; set; }
        public string? Score { get; set; }

        public DateTime AttemptedDate { get; set; } = DateTime.Now;
    }
}