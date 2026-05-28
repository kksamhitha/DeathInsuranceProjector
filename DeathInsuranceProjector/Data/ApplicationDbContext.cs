using DeathInsuranceProjector.Models;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace DeathInsuranceProjector.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MemberModel> Members { get; set; }

        public DbSet<OccupationModel> OccupationRatings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OccupationModel>().HasData(
                 new OccupationModel
                 {
                     Occupation = "Cleaner",
                     Rating = "Light Manual",
                     Factor = 11.50m
                 },
                new OccupationModel
                {
                    Occupation = "Doctor",
                    Rating = "Professional",
                    Factor = 1.50m
                },
                new OccupationModel
                {
                    Occupation = "Author",
                    Rating = "White Collar",
                    Factor = 2.25m
                },
                new OccupationModel
                {
                    Occupation = "Farmer",
                    Rating = "Heavy Manual",
                    Factor = 31.75m
                },
                new OccupationModel
                {
                    Occupation = "Mechanic",
                    Rating = "Heavy Manual",
                    Factor = 31.75m
                },
                new OccupationModel
                {
                    Occupation = "Florist",
                    Rating = "Light Manual",
                    Factor = 11.50m
                },
                new OccupationModel
                {
                    Occupation = "Other",
                    Rating = "Heavy Manual",
                    Factor = 31.75m
                }
            );
        }
    }
}
