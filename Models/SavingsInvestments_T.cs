using System;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerCore.Models
{
    public class SavingsInvestments
    {
        [Key]
        public int SavingsInvestmentsId { get; set; }

        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime TDate { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        [Display(Name = "Retirement Savings")]
        [DataType(DataType.Currency)]
        public decimal RetirementSavings { get; set; }

        [Display(Name = "Emergency Fund")]
        [DataType(DataType.Currency)]
        public decimal EmergencyFund { get; set; }

        [Display(Name = "Stocks")]
        [DataType(DataType.Currency)]
        public decimal Stocks { get; set; }

        [Display(Name = "Bonds")]
        [DataType(DataType.Currency)]
        public decimal Bonds { get; set; }

        [Display(Name = "Other Investments")]
        [DataType(DataType.Currency)]
        public decimal Investments { get; set; }
    }
}