using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace ExpenseTrackerCore.Models
{
    public class YearlyExpensive
    {
        public string SelectedYear { get; set; }
        public List<SelectListItem> YearList { get; set; }
        public List<CategoryTotal> YearlyCategoryTotals { get; set; }

        // Section 2
        public string SelectedCategory { get; set; }
        public string SelectedYearForCategory { get; set; }
        public decimal? TotalForCategoryYear { get; set; }
        public decimal? TotalForCategoryYear1 { get; set; }
        public List<SelectListItem> CategoryList { get; set; }
    }

    public class CategoryTotal
    {
        public string CategoryName { get; set; }
        public decimal Total { get; set; }
    }

}