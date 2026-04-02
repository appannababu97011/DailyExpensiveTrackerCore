using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Income Calculation
            var Job = _context.IncomeEntry.Sum(i => (decimal?)i.Job) ?? 0;
            var investment = _context.IncomeEntry.Sum(i => (decimal?)i.Investment) ?? 0;
            var Business = _context.IncomeEntry.Sum(i => (decimal?)i.Business) ?? 0;

            ViewBag.TotalAmount = Job + investment + Business;

            // Expense Calculations
            decimal FoodDiningTotal = _context.FoodDining.Select(f =>
                (decimal?)f.FastFood + (decimal?)f.Snacks +
                (decimal?)f.Groceried + (decimal?)f.Restaurants).Sum() ?? 0;

            decimal TransportationTotal = _context.Transportation.Select(tt =>
                (decimal?)tt.Fuel + (decimal?)tt.ParkingFees +
                (decimal?)tt.PublicTransport + (decimal?)tt.VehicleMaintenance).Sum() ?? 0;

            decimal EntertainmentTotal = _context.Entertainments.Select(t =>
                (decimal?)t.Books + (decimal?)t.Gaming +
                (decimal?)t.Movies + (decimal?)t.Subscriptions).Sum() ?? 0;

            decimal HealthCareTotal = _context.Healthcare.Select(t =>
                (decimal?)t.Medicines + (decimal?)t.MedicalTest + (decimal?)t.DoctorVisits).Sum() ?? 0;

            decimal HousingTotal = _context.Housing.Select(t =>
                (decimal?)t.Eletricity + (decimal?)t.Gas + (decimal?)t.HomeRepairs +
                (decimal?)t.Internet + (decimal?)t.PropertyTaxes + (decimal?)t.Rent + (decimal?)t.Water).Sum() ?? 0;

            decimal PersonalCareTotal = _context.PersonalCare.Select(t =>
                (decimal?)t.Gym + (decimal?)t.Haircut +
                (decimal?)t.Skincare + (decimal?)t.Toiletries).Sum() ?? 0;

            decimal SavingsInvestmentsTotal = _context.SavingsInvestments.Select(t =>
                (decimal?)t.Bonds + (decimal?)t.EmergencyFund +
                (decimal?)t.Investments + (decimal?)t.RetirementSavings +
                (decimal?)t.Stocks).Sum() ?? 0;

            ViewBag.TotalExpensive = FoodDiningTotal + EntertainmentTotal + TransportationTotal +
                                     HousingTotal + HealthCareTotal + SavingsInvestmentsTotal + PersonalCareTotal;

            ViewBag.RemainingBalance = ViewBag.TotalAmount - ViewBag.TotalExpensive;

            ViewBag.CategoryData = new List<CategoryChartData>
            {
                new CategoryChartData { Category = "Food & Dining", Total = FoodDiningTotal },
                new CategoryChartData { Category = "Transportation", Total = TransportationTotal },
                new CategoryChartData { Category = "Entertainment", Total = EntertainmentTotal },
                new CategoryChartData { Category = "Healthcare", Total = HealthCareTotal },
                new CategoryChartData { Category = "Housing", Total = HousingTotal },
                new CategoryChartData { Category = "Personal Care", Total = PersonalCareTotal },
                new CategoryChartData { Category = "Savings & Investments", Total = SavingsInvestmentsTotal }
            };

            return View();
        }
    }
}