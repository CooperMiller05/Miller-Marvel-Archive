namespace MarvelArchive.Models
{
    public class CharacterLocation
    {
        public int CharacterId { get; set; }
        public Character Character { get; set; } = null!;
        public int LocationId { get; set; }
        public MapLocation MapLocation { get; set; } = null!;
        public string RelationshipType { get; set; } = "Place of Origin";
    }
}
