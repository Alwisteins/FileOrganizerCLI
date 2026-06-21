using FileOrganizerCLI.Models;

namespace FileOrganizerCLI.Helpers
{
    public static class Logger
    {
        public static void PrintSummary(MoveSummary summary)
        {
            Console.WriteLine();
            Console.WriteLine($"{summary.MovedCount} files moved");
            Console.WriteLine($"{summary.CreatedFolders.Count} folders created");

            foreach (var folder in summary.CreatedFolders)
            {
                Console.WriteLine($"   - {folder}");
            }

            Console.WriteLine($"Total organized: {FormatSize(summary.TotalBytesMoved)}");

            if (summary.SkippedCount > 0)
            {
                Console.WriteLine($"{summary.SkippedCount} files skipped");
            }
        }

        private static string FormatSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB" };
            double size = bytes;
            int unitIndex = 0;

            while (size >= 1024 && unitIndex < units.Length - 1)
            {
                size /= 1024;
                unitIndex++;
            }

            return $"{size:0.##} {units[unitIndex]}";
        }
    }
}