using FileOrganizerCLI.Helpers;
using FileOrganizerCLI.Models;

namespace FileOrganizerCLI
{
    internal class Program
    {
        static void Main(string[] args) {
            Organizer organizer = new Organizer();

            string targetFolder = @"C:\Users\[username]\Downloads";

            List<Organizer.FileMetadata> foundFiles = organizer.ScanFolder(targetFolder);

            if (foundFiles.Count != 0)
            {
                Console.WriteLine($"Berhasil menemukan {foundFiles.Count} file untuk dikelompokkan!");
                foreach (var file in foundFiles)
                {
                    Console.WriteLine($"- {file.Name} - {file.SizeInBytes} - ({file.Extension})");
                }
                MoveSummary summary = organizer.MoveFiles(foundFiles, targetFolder);
                Logger.PrintSummary(summary);
            }
        }
    }
}
