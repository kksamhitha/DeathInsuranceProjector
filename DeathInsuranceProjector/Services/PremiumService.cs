using DeathInsuranceProjector.Models;

namespace DeathInsuranceProjector.Services
{
    public class PremiumService
    {
        public List<OccupationModel> GetOccupations()
        {
            return new List<OccupationModel>
            {
                new OccupationModel
                {
                    Occupation = "Cleaner",
                    Rating = "Light Manual",+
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
            };
        }

        public decimal CalculatePremium(MemberModel member)
        {
            var occupations = GetOccupations();

            var selectedOccupation = occupations
                .FirstOrDefault(x => x.Occupation == member.Occupation);

            if (selectedOccupation == null)
            {
                throw new Exception("Invalid Occupation Selected");
            }

            decimal factor = selectedOccupation.Factor;

            decimal premium =
                (member.DeathSumInsured * factor * member.AgeNextBirthday / 1000) / 12;

            return Math.Round(premium, 2);
        }
    }
}