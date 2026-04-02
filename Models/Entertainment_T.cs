using System;

namespace ExpenseTrackerCore.Models
{
    public class Entertainment
    {
        public int EntertainmentId { get; set; }
        public DateTime TDate { get; set; }
        public string Description { get; set; }
        public decimal Movies { get; set; }
        public decimal Subscriptions { get; set; }
        public decimal Books { get; set; }
        public decimal Gaming { get; set; }
    }
}