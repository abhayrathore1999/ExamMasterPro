using ExamMasterPro.Models;

namespace ExamMasterPro.Data
{
    public static class AdminSeeder
    {
        public static void SeedAdmin(ApplicationDbContext context)
        {
            if (!context.AdminUsers.Any())
            {
                context.AdminUsers.Add(new AdminUser
                {
                    FullName = "System Administrator",
                    UserName = "admin",
                    Password = "CHANGE_ME_AFTER_FIRST_LOGIN",
                    Role = "SuperAdmin",
                    IsActive = true
                });

                context.SaveChanges();
            }
        }
    }
}