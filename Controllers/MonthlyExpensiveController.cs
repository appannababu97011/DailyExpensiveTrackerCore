using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseTrackerCore.Controllers
{
    public class MonthlyExpensiveController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MonthlyExpensiveController(ApplicationDbContext context)
        {
            _context = context;
        }

        private List<SelectListItem> GetCategoryList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Select Category", Value = "" },
                new SelectListItem { Text = "Food & Dining", Value = "Food & Dining" },
                new SelectListItem { Text = "Housing", Value = "Housing" },
                new SelectListItem { Text = "Transportation", Value = "Transportation" },
                new SelectListItem { Text = "Personal Care", Value = "Personal Care" },
                new SelectListItem { Text = "Entertainment", Value = "Entertainment" },
                new SelectListItem { Text = "Health Care", Value = "Health Care" },
                new SelectListItem { Text = "Savings & Investment", Value = "Savings & Investment" }
            };
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new MonthlyExpensive
            {
                listItems = GetCategoryList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Index(MonthlyExpensive model)
        {
            decimal total = 0;

            var currentDate = DateTime.Now;
            var currentMonth = currentDate.Month;
            var currentYear = currentDate.Year;

            switch (model.Categories)
            {
                case "Food & Dining":
                    total = _context.FoodDining
                        .Where(f => f.Tdate.Month == currentMonth &&
                                    f.Tdate.Year == currentYear)
                        .Sum(f => (decimal)((f.FastFood) + (f.Snacks) + (f.Restaurants) + (f.Groceried)));
                    break;

                case "Housing":
                    total = _context.Housing
                        .Where(f => f.TDate.Month == currentMonth &&
                                    f.TDate.Year == currentYear)
                        .Sum(f => (decimal?)((f.Eletricity) + (f.Gas) +
                                             (f.HomeRepairs) + (f.Internet))) ?? 0;
                    break;

                case "Transportation":
                    total = _context.Transportation
                        .Where(f => f.TDate.Month == currentMonth &&
                                    f.TDate.Year == currentYear)
                        .Sum(f => (decimal?)((f.Fuel ?? 0) + (f.ParkingFees ?? 0) +
                                             (f.PublicTransport ?? 0))) ?? 0;
                    break;

                case "Personal Care":
                    total = _context.PersonalCare
                        .Where(f => f.TDate.Month == currentMonth &&
                                    f.TDate.Year == currentYear)
                        .Sum(f => (decimal?)((f.Gym ?? 0) + (f.Haircut ?? 0) +
                                             (f.Skincare ?? 0))) ?? 0;
                    break;

                case "Entertainment":
                    total = _context.Entertainments
                        .Where(f => f.TDate.Month == currentMonth &&
                                    f.TDate.Year == currentYear)
                        .Sum(f => (decimal?)((f.Books) + (f.Gaming) +
                                             (f.Movies) + (f.Subscriptions))) ?? 0;
                    break;

                case "Health Care":
                    total = _context.Healthcare
                        .Where(f => f.TDate.Month == currentMonth &&
                                    f.TDate.Year == currentYear)
                        .Sum(f => (decimal?)((f.DoctorVisits) + (f.MedicalTest) +
                                             (f.Medicines))) ?? 0;
                    break;

                case "Savings & Investment":
                    total = _context.SavingsInvestments
                        .Where(f => f.TDate.Month == currentMonth &&
                                    f.TDate.Year == currentYear)
                        .Sum(f => (decimal?)((f.Bonds) + (f.EmergencyFund) +
                                             (f.Investments) + (f.RetirementSavings))) ?? 0;
                    break;
            }

            model.listItems = GetCategoryList();
            model.MonthlySpent = total;

            // 🔥 Date Range Logic
            if (model.StartDate != null && model.EndDate != null)
            {
                DateTime startDate = model.StartDate.Value;
                DateTime endDate = model.EndDate.Value;

                decimal totalAmount = 0;

                switch (model.Categories1)
                {
                    case "Food & Dining":
                        totalAmount = _context.FoodDining
                            .Where(s => s.Tdate >= startDate && s.Tdate <= endDate)
                            .Select(f => (decimal)(f.FastFood + f.Snacks + (f.Groceried) + (f.Restaurants)))
                            .Sum();
                        break;

                    case "Transportation":
                        totalAmount = _context.Transportation
                            .Where(t => t.TDate >= startDate && t.TDate <= endDate)
                            .Select(tt => (decimal?)((tt.Fuel ?? 0) + (tt.ParkingFees ?? 0) +
                                                     (tt.PublicTransport ?? 0) + (tt.VehicleMaintenance ?? 0)))
                            .Sum() ?? 0;
                        break;

                    case "Entertainment":
                        totalAmount = _context.Entertainments
                            .Where(e => e.TDate >= startDate && e.TDate <= endDate)
                            .Select(t => (decimal?)((t.Books) + (t.Gaming) +
                                                    (t.Movies) + (t.Subscriptions)))
                            .Sum() ?? 0;
                        break;

                    case "Health Care":
                        totalAmount = _context.Healthcare
                            .Where(h => h.TDate >= startDate && h.TDate <= endDate)
                            .Select(t => (decimal?)((t.Medicines) + (t.MedicalTest) + (t.DoctorVisits)))
                            .Sum() ?? 0;
                        break;

                    case "Housing":
                        totalAmount = _context.Housing
                            .Where(h => h.TDate >= startDate && h.TDate <= endDate)
                            .Select(t => (decimal?)(
                                t.Eletricity + t.Gas +
                                t.HomeRepairs + t.Internet +
                                t.PropertyTaxes + t.Rent +
                                t.Water))
                            .Sum() ?? 0;
                        break;

                    case "Personal Care":
                        totalAmount = _context.PersonalCare
                            .Where(p => p.TDate >= startDate && p.TDate <= endDate)
                            .Select(t => (decimal?)((t.Gym ?? 0) + (t.Haircut ?? 0) +
                                                    (t.Skincare ?? 0) + (t.Toiletries ?? 0)))
                            .Sum() ?? 0;
                        break;

                    case "Savings & Investment":
                        totalAmount = _context.SavingsInvestments
                            .Where(s => s.TDate >= startDate && s.TDate <= endDate)
                            .Select(t => (decimal?)(
                                (t.Bonds) +
                                (t.EmergencyFund) +
                                (t.Investments) +
                                (t.RetirementSavings) +
                                (t.Stocks)))
                            .Sum() ?? 0;
                        break;
                }

                model.TotalAmount = totalAmount;
            }

            return View(model);
        }
    }
}