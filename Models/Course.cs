namespace ExamMasterPro.Models
{
    public class Course
    {
        public int Id { get; set; }

        public string CourseName { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }
    }
}