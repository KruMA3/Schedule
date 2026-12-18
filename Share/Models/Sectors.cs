namespace Share.Models
{
    public class Sectors
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string SectorName { get; set; } = string.Empty;
    }
}
