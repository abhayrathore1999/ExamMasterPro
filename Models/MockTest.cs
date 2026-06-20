using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamMasterPro.Models
{
    public class MockTest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string TestName { get; set; }

        [Required]
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        [Required]
        public int TotalQuestions { get; set; }

        [Required]
        public int TimerMinutes { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public List<MockTestSubject>? MockTestSubjects { get; set; }
    }
}