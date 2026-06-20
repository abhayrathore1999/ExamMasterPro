using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamMasterPro.Models
{
    public class StudentCourseAccess
    {
        [Key]
        public int Id { get; set; }

        public int StudentUserId { get; set; }

        [ForeignKey("StudentUserId")]
        public StudentUser? StudentUser { get; set; }

        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }
    }
}