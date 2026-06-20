using Microsoft.AspNetCore.Mvc;
using ExamMasterPro.Data;
using ExamMasterPro.Models;

namespace ExamMasterPro.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SettingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userName = HttpContext.Session.GetString("UserName");
            var admin = _context.AdminUsers.FirstOrDefault(a => a.UserName == userName);
            ViewBag.Users = _context.StudentUsers.ToList();
            return View(admin);
        }

        [HttpPost]
        public IActionResult UpdateProfile(string FullName)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var admin = _context.AdminUsers.FirstOrDefault(a => a.UserName == userName);

            if (admin != null)
            {
                admin.FullName = FullName;
                _context.SaveChanges();
                TempData["Success"] = "Profile updated successfully.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ChangePassword(string CurrentPassword, string NewPassword)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var admin = _context.AdminUsers.FirstOrDefault(a => a.UserName == userName);

            if (admin == null)
            {
                TempData["Error"] = "Admin not found.";
                return RedirectToAction("Index");
            }

            if (admin.Password != CurrentPassword)
            {
                TempData["Error"] = "Current Password is incorrect.";
                return RedirectToAction("Index");
            }

            admin.Password = NewPassword;
            _context.SaveChanges();
            TempData["Success"] = "Password changed successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateUser(int Id, string FullName, string UserName, string Password)
        {
            var user = _context.StudentUsers.Find(Id);

            if (user != null)
            {
                user.FullName = FullName;
                user.UserName = UserName;
                user.Password = Password;
                _context.SaveChanges();
                TempData["Success"] = "User updated successfully.";
            }

            return RedirectToAction("Index");
        }
    }
}