using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamMasterPro.Models
{
    public class MockTestSubject
    {
        [Key]
        public int Id { get; set; }

        public int MockTestId { get; set; }

        [ForeignKey("MockTestId")]
        public MockTest? MockTest { get; set; }

        public int SubjectId { get; set; }

        [ForeignKey("SubjectId")]
        public Subject? Subject { get; set; }
    }
}