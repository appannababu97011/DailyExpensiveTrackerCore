using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseTrackerCore.Models
{
    public class IncomeReport
    {
        public string Months { get; set; }
        public List<SelectListItem> MonthsList { get; set; } 

        public decimal? IncomeAmount { get; set; }

        public string Years { get; set; }
        public List<YearList> YearlyList { get; set; }
    }

    public class YearList
    {
        public string Year { get; set; }
        public decimal? YearlyAmount { get; set; }

    }
}