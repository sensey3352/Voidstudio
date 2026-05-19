namespace VoidStudio.Models
{
    public class TattooWork
    {
        public int Id { get; set; }

        public string ImageUrl { get; set; }

        public string Description { get; set; }

        public int ArtistId { get; set; }

        public Artist Artist { get; set; }
    }
}
