using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class TotalExpensiveReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TotalExpensiveReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Index
        public IActionResult Index()
        {
            return View();
        }

        // GET
        [HttpGet]
        public IActionResult TotoaExpensiveReport()
        {
            return View(new TotalExpensive());
        }

        // POST
        [HttpPost]
        public IActionResult TotoaExpensiveReport(TotalExpensive model)
        {
            if (model.StartDate != null && model.EndDate != null)
            {
                var startDate = model.StartDate.Value;
                var endDate = model.EndDate.Value;

                decimal foodDiningTotal = _context.FoodDining
                    .Where(s => s.Tdate >= startDate && s.Tdate <= endDate)
                    .Select(f => (decimal?)((f.FastFood) + (f.Snacks) +
                                            (f.Groceried) + (f.Restaurants)))
                    .Sum() ?? 0;

                decimal transportationTotal = _context.Transportation
                    .Where(t => t.TDate >= startDate && t.TDate <= endDate)
                    .Select(tt => (decimal?)((tt.Fuel ?? 0) + (tt.ParkingFees ?? 0) +
                                             (tt.PublicTransport ?? 0) + (tt.VehicleMaintenance ?? 0)))
                    .Sum() ?? 0;

                decimal entertainmentTotal = _context.Entertainments
                    .Where(e => e.TDate >= startDate && e.TDate <= endDate)
                    .Select(t => (decimal?)((t.Books) + (t.Gaming) +
                                            (t.Movies) + (t.Subscriptions)))
                    .Sum() ?? 0;

                decimal healthCareTotal = _context.Healthcare
                    .Where(h => h.TDate >= startDate && h.TDate <= endDate)
                    .Select(t => (decimal?)((t.Medicines) + (t.MedicalTest) +
                                            (t.DoctorVisits)))
                    .Sum() ?? 0;

                decimal housingTotal = _context.Housing
                    .Where(h => h.TDate >= startDate && h.TDate <= endDate)
                    .Select(t => (decimal?)((t.Eletricity) + (t.Gas) +
                                            (t.HomeRepairs) + (t.Internet) +
                                            (t.PropertyTaxes) + (t.Rent) +
                                            (t.Water)))
                    .Sum() ?? 0;    

                decimal personalCareTotal = _context.PersonalCare
                    .Where(p => p.TDate >= startDate && p.TDate <= endDate)
                    .Select(t => (decimal?)((t.Gym) + (t.Haircut) +
                                            (t.Skincare) + (t.Toiletries)))
                    .Sum() ?? 0;

                decimal savingsInvestmentsTotal = _context.SavingsInvestments
                    .Where(s => s.TDate >= startDate && s.TDate <= endDate)
                    .Select(t => (decimal?)((t.Bonds) + (t.EmergencyFund) +
                                            (t.Investments) + (t.RetirementSavings) +
                                            (t.Stocks)))
                    .Sum() ?? 0;

                model.TotalAmount =
                    foodDiningTotal +
                    entertainmentTotal +
                    transportationTotal +
                    housingTotal +
                    healthCareTotal +
                    savingsInvestmentsTotal +
                    personalCareTotal;
            }

            return View(model);
        }
    }
}