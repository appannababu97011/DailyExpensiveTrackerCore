using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;

namespace ExpenseTrackerCore.Controllers
{
    public class IncomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IncomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Income
        [HttpGet]
        public IActionResult Index()
        {
            var model = new IncomeReport
            {
                MonthsList = GetMonthlyList()
            };

            return View(model);
        }

        // POST: Income
        [HttpPost]
        public IActionResult Index(IncomeReport model)
        {
            decimal total = 0;
            var currentYear = DateTime.Now.Year;

            decimal job = 0;
            decimal business = 0;
            decimal investment = 0;

            if (!string.IsNullOrEmpty(model.Months))
            {
                var selectedMonth = DateTime.ParseExact(
                    model.Months,
                    "MMMM",
                    CultureInfo.InvariantCulture
                ).Month;

                var incomeEntries = _context.IncomeEntry
                    .Where(i => i.TDate.Month == selectedMonth &&
                                i.TDate.Year == currentYear)
                    .ToList();

                job = incomeEntries.Sum(i => i.Job ?? 0);
                business = incomeEntries.Sum(i => i.Business ?? 0);
                investment = incomeEntries.Sum(i => i.Investment ?? 0);

                total = job + business + investment;
            }

            model.MonthsList = GetMonthlyList();
            model.IncomeAmount = total;

            ViewBag.JobIncome = job;
            ViewBag.BusinessIncome = business;
            ViewBag.InvestmentIncome = investment;

            return View(model);
        }

        private List<SelectListItem> GetMonthlyList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Select Month", Value = "" },
                new SelectListItem { Text = "January", Value = "January" },
                new SelectListItem { Text = "February", Value = "February" },
                new SelectListItem { Text = "March", Value = "March" },
                new SelectListItem { Text = "April", Value = "April" },
                new SelectListItem { Text = "May", Value = "May" },
                new SelectListItem { Text = "June", Value = "June" },
                new SelectListItem { Text = "July", Value = "July" },
                new SelectListItem { Text = "August", Value = "August" },
                new SelectListItem { Text = "September", Value = "September" },
                new SelectListItem { Text = "October", Value = "October" },
                new SelectListItem { Text = "November", Value = "November" },
                new SelectListItem { Text = "December", Value = "December" }
            };
        }
    }
}