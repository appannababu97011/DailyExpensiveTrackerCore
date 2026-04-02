using Microsoft.EntityFrameworkCore;
using ExpenseTrackerCore.Models;

namespace ExpenseTrackerCore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Existing tables
        public DbSet<Entertainment> Entertainments { get; set; }
        public DbSet<FoodDining> FoodDining { get; set; }

        // Add remaining tables (based on your EDMX)
        public DbSet<Healthcare> Healthcare { get; set; }
        public DbSet<Housing> Housing { get; set; }
        public DbSet<IncomeEntry> IncomeEntry { get; set; }
        public DbSet<PersonalCare> PersonalCare { get; set; }
        public DbSet<SavingsInvestments> SavingsInvestments { get; set; }
        public DbSet<Transportation> Transportation { get; set; }
        public DbSet<Users_T> Users_T { get; set; }
    }
}