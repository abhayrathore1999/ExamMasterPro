using Microsoft.EntityFrameworkCore;
using ExamMasterPro.Models;

namespace ExamMasterPro.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentUser> StudentUsers { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<MockTest> MockTests { get; set; }
        public DbSet<MockTestSubject> MockTestSubjects { get; set; }
        public DbSet<StudentCourseAccess> StudentCourseAccesses { get; set; }
        public DbSet<TestResult> TestResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Subject)
                .WithMany()
                .HasForeignKey(q => q.SubjectId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Question>()
                .HasOne(q => q.Course)
                .WithMany()
                .HasForeignKey(q => q.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MockTestSubject>()
                .HasOne(m => m.MockTest)
                .WithMany(m => m.MockTestSubjects)
                .HasForeignKey(m => m.MockTestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MockTestSubject>()
                .HasOne(m => m.Subject)
                .WithMany()
                .HasForeignKey(m => m.SubjectId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentCourseAccess>()
                .HasOne(s => s.StudentUser)
                .WithMany()
                .HasForeignKey(s => s.StudentUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentCourseAccess>()
                .HasOne(s => s.Course)
                .WithMany()
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<TestResult>()
                .HasOne(t => t.StudentUser)
                .WithMany()
                .HasForeignKey(t => t.StudentUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TestResult>()
                .HasOne(t => t.MockTest)
                .WithMany()
                .HasForeignKey(t => t.MockTestId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}