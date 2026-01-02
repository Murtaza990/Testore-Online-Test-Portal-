using CandidateSystem.Data;
using CandidateSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace CandidateSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Try matching Manager first
            var manager = _context.Managers.FirstOrDefault(m => m.Username == username && m.Password == password);
            if (manager != null)
            {
                HttpContext.Session.SetString("UserRole", "Manager");
                HttpContext.Session.SetString("Username", manager.Username);
                return RedirectToAction("Dashboard", "Manager");
            }

            // If not manager, try matching Candidate
            var candidate = _context.Candidates.FirstOrDefault(c => c.Username == username && c.Password == password);
            if (candidate != null)
            {
                //if (candidate.IsTestCompleted)
                //{
                //    ViewBag.Error = "You have already completed the test. You cannot login again.";
                //    return View();
                //}
                
                HttpContext.Session.SetString("UserRole", "Candidate");
                HttpContext.Session.SetInt32("CandidateId", candidate.Id);
                HttpContext.Session.SetString("Username", candidate.Username);
                return RedirectToAction("Dashboard", "Test");
            }

            ViewBag.Error = "Invalid Username or Password";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
