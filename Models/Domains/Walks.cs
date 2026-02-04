namespace NZWalks.API.Models.Domains
{
    public class Walks
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public Double LengthInKm { get; set; }

        public String? WalkImageUrl { get; set; }

        //Foreign Keys
        public Guid RegionsId { get; set; }

        public Guid DifficultyId { get; set; }

        //Navigation Property
        public Difficulty Difficulty { get; set; }

        public Regions Regions { get; set; }

    }
}
