using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseTrackerCore.Models
{
    public class MonthlyExpensive
    {
        public string Categories { get; set; }
        public List<SelectListItem> listItems { get; set; }
        public decimal? MonthlySpent { get; set; }


        public string Categories1 { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}