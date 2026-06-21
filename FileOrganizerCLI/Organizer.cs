using FileOrganizerCLI.Models;

namespace FileOrganizerCLI
{
    internal class Organizer
    {
        public class FileMetadata
        {
            public string Name { get; set; }
            public string Extension { get; set; }
            public long SizeInBytes { get; set; }
        }

        public List<FileMetadata> ScanFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine($"[Error] folder tidak ditemukan: {folderPath}");
                return new List<FileMetadata>();
            }

            var files = Directory.EnumerateFiles(folderPath);
            List<FileMetadata> fileList = new List<FileMetadata>();

            foreach (string filePath in files)
            {
                FileInfo fileInfo = new FileInfo(filePath);

                FileMetadata metadata = new FileMetadata
                {
                    Name = fileInfo.Name,
                    Extension = fileInfo.Extension.TrimStart('.'),
                    SizeInBytes = fileInfo.Length
                };

                fileList.Add(metadata);
            }

            if (fileList.Count == 0)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine(" 💡 Info: Folder kosong atau tidak ditemukan. ");
                Console.WriteLine(" Tidak ada file yang bisa dipindahkan.");
                Console.WriteLine("--------------------------------------------------");
            }

            return fileList;
        }

        public MoveSummary MoveFiles(List<FileMetadata> files, string basePath)
        {
            FileRules rules = new FileRules();
            MoveSummary summary = new MoveSummary();

            foreach (FileMetadata filePath in files)
            {
                string folderName = rules.GetFolder(filePath.Extension);
                string destinationFolder = Path.Combine(basePath, folderName);
                if (!Directory.Exists(destinationFolder))
                {
                    Directory.CreateDirectory(destinationFolder);
                    summary.CreatedFolders.Add(destinationFolder);
                }

                string sourceFilePath = Path.Combine(basePath, filePath.Name);
                string destinationFilePath = Path.Combine(destinationFolder, filePath.Name);
                if (File.Exists(destinationFilePath))
                {
                    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath.Name);
                    string extension = Path.GetExtension(filePath.Name);

                    int counter = 1;

                    while (File.Exists(destinationFilePath))
                    {
                        string newFileName = $"({counter}) {fileNameWithoutExtension}{extension}";
                        destinationFilePath = Path.Combine(destinationFolder, newFileName);
                        counter++;
                    }
                }

                try
                {
                    File.Move(sourceFilePath, destinationFilePath);
                    summary.MovedCount++;
                    summary.TotalBytesMoved += filePath.SizeInBytes;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Error] Gagal memindahkan file: {filePath.Name}. Error: {ex.Message}");
                    summary.SkippedCount++;
                }
            }

            return summary;
        }
    }
}