namespace ExpenseTrackerCore.Models
{
    public class PersonalCare
    {
        public int PersonalCareId { get; set; }
        public DateTime TDate { get; set; }
        public string Description { get; set; }
        public decimal? Haircut { get; set; }
        public decimal? Skincare { get; set; }
        public decimal? Toiletries { get; set; }
        public decimal? Gym { get; set; }
    }
}