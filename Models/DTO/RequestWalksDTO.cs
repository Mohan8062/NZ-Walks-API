using NZWalks.API.Models.Domains;
using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
    public class RequestWalksDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Description { get; set; }

        [Required]
        [Range(0, 100)]
        public Double LengthInKm { get; set; }

        public String? WalkImageUrl { get; set; }

        //Foreign Keys
        [Required]
        public Guid DifficultyId { get; set; }

        [Required]
        public Guid RegionsId { get; set; }
    }
}
