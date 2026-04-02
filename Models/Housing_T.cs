namespace ExpenseTrackerCore.Models
{
    public class Housing
    {
        public int HousingId { get; set; }
        public DateTime TDate { get; set; }
        public string Description { get; set; }
        public decimal Rent { get; set; }
        public decimal Eletricity { get; set; }
        public decimal Water { get; set; }
        public decimal Internet { get; set; }
        public decimal Gas { get; set; }
        public decimal PropertyTaxes { get; set; }
        public decimal HomeRepairs { get; set; }
    }
}