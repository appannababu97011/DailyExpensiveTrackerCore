using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class YearlyExpensiveController : Controller
    {
        private readonly ApplicationDbContext _context;

        public YearlyExpensiveController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new YearlyExpensive
            {
                YearList = GetYearList(),
                CategoryList = GetCategoryList()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(YearlyExpensive model)
        {
            if (!int.TryParse(model.SelectedYear, out int selectedYear))
                selectedYear = DateTime.Now.Year;

            var results = new List<CategoryTotal>
            {
                new CategoryTotal
                {
                    CategoryName = "Food & Dining",
                    Total = _context.FoodDining
                        .Where(f => f.Tdate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.FastFood) +
                            (f.Snacks) +
                            (f.Restaurants) +
                            (f.Groceried)
                        )) ?? 0
                },
                new CategoryTotal
                {
                    CategoryName = "Housing",
                    Total = _context.Housing
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.Eletricity) +
                            (f.Rent) +
                            (f.Gas) +
                            (f.HomeRepairs) +
                            (f.PropertyTaxes) +
                            (f.Internet)
                        )) ?? 0
                },
                new CategoryTotal
                {
                    CategoryName = "Transportation",
                    Total = _context.Transportation
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.Fuel) +
                            (f.ParkingFees) +
                            (f.VehicleMaintenance) +
                            (f.PublicTransport)
                        )) ?? 0
                },
                new CategoryTotal
                {
                    CategoryName = "Personal Care",
                    Total = _context.PersonalCare
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.Gym) +
                            (f.Toiletries) +
                            (f.Haircut) +
                            (f.Skincare)
                        )) ?? 0
                },
                new CategoryTotal
                {
                    CategoryName = "Entertainment",
                    Total = _context.Entertainments
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.Books) +
                            (f.Gaming) +
                            (f.Movies) +
                            (f.Subscriptions)
                        )) ?? 0
                },
                new CategoryTotal
                {
                    CategoryName = "Health Care",
                    Total = _context.Healthcare
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.DoctorVisits) +
                            (f.MedicalTest) +
                            (f.Medicines)
                        )) ?? 0
                },
                new CategoryTotal
                {
                    CategoryName = "Savings & Investments",
                    Total = _context.SavingsInvestments
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.Bonds) +
                            (f.Stocks) +
                            (f.EmergencyFund) +
                            (f.Investments) +
                            (f.RetirementSavings)
                        )) ?? 0
                }
            };

            model.TotalForCategoryYear = results.Sum(r => r.Total);
            model.YearList = GetYearList();
            model.CategoryList = GetCategoryList();
            model.YearlyCategoryTotals = results;

            return View(model);
        }

        [HttpPost]
        public IActionResult SearchCategoryYear(YearlyExpensive model)
        {
            if (!int.TryParse(model.SelectedYearForCategory, out int selectedYear))
                selectedYear = DateTime.Now.Year;

            decimal total = 0;

            switch (model.SelectedCategory)
            {
                case "Food & Dining":
                    total = _context.FoodDining
                        .Where(f => f.Tdate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (   f.FastFood) +
                            (f.Snacks) +
                            (f.Restaurants) +
                            (f.Groceried)
                        )) ?? 0;
                    break;

                case "Housing":
                    total = _context.Housing
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.Eletricity) +
                            (f.Gas) +
                            (f.HomeRepairs) +
                            (f.PropertyTaxes) +
                            (f.Water) +
                            (f.Rent) +
                            (f.Internet)
                        )) ?? 0;
                    break;

                case "Transportation":
                    total = _context.Transportation
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.Fuel) +
                            (f.ParkingFees) +
                            (f.VehicleMaintenance) +
                            (f.PublicTransport)
                        )) ?? 0;
                    break;

                case "Personal Care":
                    total = _context.PersonalCare
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.Gym) +
                            (f.Toiletries) +
                            (f.Haircut) +
                            (f.Skincare)
                        )) ?? 0;
                    break;

                case "Entertainment":
                    total = _context.Entertainments
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.Books) +
                            (f.Gaming) +
                            (f.Movies) +
                            (f.Subscriptions)
                        )) ?? 0;
                    break;

                case "Health Care":
                    total = _context.Healthcare
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.DoctorVisits) +
                            (f.MedicalTest) +
                            (f.Medicines)
                        )) ?? 0;
                    break;

                case "Savings & Investment":
                    total = _context.SavingsInvestments
                        .Where(f => f.TDate.Year == selectedYear)
                        .Sum(f => (decimal?)(
                            (f.Bonds) +
                            (f.Stocks) +
                            (f.EmergencyFund) +
                            (f.Investments) +
                            (f.RetirementSavings)
                        )) ?? 0;
                    break;
            }

            model.TotalForCategoryYear1 = total;
            model.YearList = GetYearList();
            model.CategoryList = GetCategoryList();

            return View("Index", model);
        }

        private List<SelectListItem> GetYearList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Select Year", Value = "" },
                new SelectListItem { Text = "2023", Value = "2023" },
                new SelectListItem { Text = "2024", Value = "2024" },
                new SelectListItem { Text = "2025", Value = "2025" },
                new SelectListItem { Text = "2026", Value = "2026" },
                new SelectListItem { Text = "2027", Value = "2027" },
                new SelectListItem { Text = "2028", Value = "2028" },
                new SelectListItem { Text = "2029", Value = "2029" },
                new SelectListItem { Text = "2030", Value = "2030" }
            };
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
    }
}