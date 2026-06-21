namespace FileOrganizerCLI
{
    internal class FileRules
    {
        Dictionary<string, string> rules = new Dictionary<string, string>()
        {
            // ----- IMAGES -----
            { "jpg", "Images" },
            { "jpeg", "Images" },
            { "png", "Images" },
            { "gif", "Images" },
            { "bmp", "Images" },
            { "webp", "Images" },
            { "svg", "Images" },
            { "ico", "Images" },

            // ----- VIDEOS -----
            { "mp4", "Videos" },
            { "avi", "Videos" },
            { "mkv", "Videos" },
            { "mov", "Videos" },
            { "wmv", "Videos" },
            { "flv", "Videos" },

            // ----- MUSIC -----
            { "mp3", "Music" },
            { "wav", "Music" },
            { "flac", "Music" },
            { "m4a", "Music" },
            { "aac", "Music" },

            // ----- DOCUMENTS -----
            { "pdf", "Documents" },
            { "docx", "Documents" },
            { "doc", "Documents" },
            { "xlsx", "Documents" },
            { "xls", "Documents" },
            { "pptx", "Documents" },
            { "ppt", "Documents" },
            { "txt", "Documents" },
            { "csv", "Documents" },

            // ----- ARCHIVES -----
            { "zip", "Archives" },
            { "rar", "Archives" },
            { "7z", "Archives" },
            { "tar", "Archives" },
            { "gz", "Archives" },

            // ----- INSTALLERS -----
            { "exe", "Installers" },
            { "msi", "Installers" },
            { "apk", "Installers" },
            { "iso", "Installers" },

            // ----- CODE -----
            { "html", "Code" },
            { "css", "Code" },
            { "js", "Code" },
            { "ts", "Code" },
            { "cs", "Code" }, 
            { "py", "Code" },
            { "json", "Code" },
            { "php", "Code" },
            { "go", "Code" }
        };

        public string GetFolder(string extension)
        {
            if (rules.TryGetValue(extension.ToLower(), out string folder))
            {
                return folder;
            }

            return "Others";
        }
    }
}
