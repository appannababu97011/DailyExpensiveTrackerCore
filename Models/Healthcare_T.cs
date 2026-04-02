using System;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerCore.Models
{
    public class Healthcare
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime TDate { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        [Display(Name = "Doctor Visits")]
        [Range(0, double.MaxValue)]
        public decimal DoctorVisits { get; set; }

        [Display(Name = "Medicines")]
        [Range(0, double.MaxValue)]
        public decimal Medicines { get; set; }

        [Display(Name = "Medical Test")]
        [Range(0, double.MaxValue)]
        public decimal MedicalTest { get; set; }
    }
}