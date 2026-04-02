using System;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerCore.Models
{
    public class Transportation
    {
        [Key]
        public int TransportationId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date")]
        public DateTime TDate { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        [Display(Name = "Fuel Expense")]
        [Range(0, double.MaxValue)]
        public decimal? Fuel { get; set; }

        [Display(Name = "Parking Fees")]
        [Range(0, double.MaxValue)]
        public decimal? ParkingFees { get; set; }

        [Display(Name = "Public Transport Expense")]
        [Range(0, double.MaxValue)]
        public decimal? PublicTransport { get; set; }

        [Display(Name = "Vehicle Maintenance Cost")]
        [Range(0, double.MaxValue)]
        public decimal? VehicleMaintenance { get; set; }
    }
}