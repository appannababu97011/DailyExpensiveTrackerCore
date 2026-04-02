using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExpenseTrackerCore.Models
{
    public class TotalExpensive
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}