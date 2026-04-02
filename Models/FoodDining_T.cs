
using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerCore.Models
{
    public class FoodDining
    {
        [Key]
        public int FoodingId { get; set; }
        public DateTime Tdate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal FastFood { get; set; }
        public decimal Snacks { get; set; }
        public decimal Groceried { get; set; }
        public decimal Restaurants { get; set; }
    }
}
