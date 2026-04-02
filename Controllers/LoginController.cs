using Microsoft.AspNetCore.Mvc;
using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Login
        [HttpGet]
        public IActionResult Index()
        {
            return View("Login");
        }

        // POST: Login
        [HttpPost]
        public IActionResult Index(Users_T model)
        {
            if (!ModelState.IsValid)
                return View("Login", model);

            var user = _context.Users_T
                .FirstOrDefault(m => m.UserName == model.UserName && m.Password == model.Password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserName", user.UserName);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.error = "Invalid User Name or Password";
            return View("Login", model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Users_T user)
        {
            if (!ModelState.IsValid)
                return View(user);

            _context.Users_T.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}