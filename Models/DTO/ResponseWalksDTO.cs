using NZWalks.API.Models.Domains;

namespace NZWalks.API.Models.DTO
{
    public class ResponseWalksDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public Double LengthInKm { get; set; }
         
        public String? WalkImageUrl { get; set; }

      
        //navigation
        public ResponseRegionsDTO Regions { get; set; }

        public ResponseDifficultDTO Difficulty { get; set; }

    }
}
