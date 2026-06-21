namespace FileOrganizerCLI.Models
{
    public class MoveSummary
    {
        public int MovedCount { get; set; } = 0;
        public int SkippedCount { get; set; } = 0;
        public long TotalBytesMoved { get; set; } = 0;
        public List<string> CreatedFolders { get; set; } = new List<string>();
    }
}
