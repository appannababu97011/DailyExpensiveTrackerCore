using System;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerCore.Models
{
    public class IncomeEntry
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime TDate { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        [Display(Name = "Job Income")]
        [DataType(DataType.Currency)]
        public decimal? Job { get; set; }

        [Display(Name = "Business Income")]
        [DataType(DataType.Currency)]
        public decimal? Business { get; set; }

        [Display(Name = "Investment Income")]
        [DataType(DataType.Currency)]
        public decimal? Investment { get; set; }
    }
}