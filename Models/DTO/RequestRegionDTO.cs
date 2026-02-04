using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
    public class RequestRegionDTO
    {
        [Required]
        [MaxLength(5,ErrorMessage = "The Code only have maximum of 5 character...")]
        public string Code { get; set; }

        [Required]
        [MaxLength(5, ErrorMessage = "The Name only have maximum of 20 character...")]
        public string Name { get; set; }

        public string? RegionImageUrl { get; set; }
    }
}
