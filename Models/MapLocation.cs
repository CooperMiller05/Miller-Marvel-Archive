namespace MarvelArchive.Models
{
    public class MapLocation
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string City {  get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? ImageURL { get; set; } = string.Empty;
        public bool IsVisible { get; set; } = true;
        public ICollection<CharacterLocation> CharacterLocations { get; set; } = new List<CharacterLocation>();
    }
}
