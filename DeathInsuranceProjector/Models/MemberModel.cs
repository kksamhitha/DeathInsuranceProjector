using System.ComponentModel.DataAnnotations;

namespace DeathInsuranceProjector.Models
{
    public class MemberModel
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        [Required]
        [Range(1, 100)]
        public int AgeNextBirthday { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Occupation { get; set; }

        [Required]
        [Range(1, double.MaxValue)]
        public decimal DeathSumInsured { get; set; }

        public decimal MonthlyPremium { get; set; }
    }
}