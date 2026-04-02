using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseTrackerCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Entertainments",
                columns: table => new
                {
                    EntertainmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Movies = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subscriptions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Books = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Gaming = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entertainments", x => x.EntertainmentId);
                });

            migrationBuilder.CreateTable(
                name: "FoodDining",
                columns: table => new
                {
                    FoodingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FastFood = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Snacks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Groceried = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Restaurants = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodDining", x => x.FoodingId);
                });

            migrationBuilder.CreateTable(
                name: "Healthcare",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DoctorVisits = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Medicines = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MedicalTest = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Healthcare", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Housing",
                columns: table => new
                {
                    HousingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Eletricity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Water = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Internet = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Gas = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PropertyTaxes = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HomeRepairs = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Housing", x => x.HousingId);
                });

            migrationBuilder.CreateTable(
                name: "IncomeEntry",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Job = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Business = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Investment = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncomeEntry", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonalCare",
                columns: table => new
                {
                    PersonalCareId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Haircut = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Skincare = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Toiletries = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Gym = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalCare", x => x.PersonalCareId);
                });

            migrationBuilder.CreateTable(
                name: "SavingsInvestments",
                columns: table => new
                {
                    SavingsInvestmentsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RetirementSavings = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EmergencyFund = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stocks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Bonds = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Investments = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavingsInvestments", x => x.SavingsInvestmentsId);
                });

            migrationBuilder.CreateTable(
                name: "Transportation",
                columns: table => new
                {
                    TransportationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Fuel = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ParkingFees = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PublicTransport = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    VehicleMaintenance = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transportation", x => x.TransportationId);
                });

            migrationBuilder.CreateTable(
                name: "Users_T",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users_T", x => x.UserId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Entertainments");

            migrationBuilder.DropTable(
                name: "FoodDining");

            migrationBuilder.DropTable(
                name: "Healthcare");

            migrationBuilder.DropTable(
                name: "Housing");

            migrationBuilder.DropTable(
                name: "IncomeEntry");

            migrationBuilder.DropTable(
                name: "PersonalCare");

            migrationBuilder.DropTable(
                name: "SavingsInvestments");

            migrationBuilder.DropTable(
                name: "Transportation");

            migrationBuilder.DropTable(
                name: "Users_T");
        }
    }
}
