using System.Collections.Generic;
using System.IO;

namespace DesktopOrganizer.Core
{
    public static class SmartSorter
    {
        private static readonly Dictionary<string, string> ExtensionMap = new()
        {
            // Images
            { ".jpg", "Images" }, { ".jpeg", "Images" }, { ".png", "Images" }, { ".gif", "Images" }, { ".bmp", "Images" }, { ".webp", "Images" }, { ".svg", "Images" },
            // Documents
            { ".doc", "Documents" }, { ".docx", "Documents" }, { ".pdf", "Documents" }, { ".txt", "Documents" }, { ".xls", "Documents" }, { ".xlsx", "Documents" }, { ".ppt", "Documents" }, { ".pptx", "Documents" }, { ".csv", "Documents" },
            // Code
            { ".cs", "Code" }, { ".js", "Code" }, { ".ts", "Code" }, { ".json", "Code" }, { ".xml", "Code" }, { ".html", "Code" }, { ".css", "Code" }, { ".py", "Code" }, { ".rs", "Code" },
            // Archives
            { ".zip", "Archives" }, { ".rar", "Archives" }, { ".7z", "Archives" }, { ".tar", "Archives" }, { ".gz", "Archives" },
            // Audio/Video
            { ".mp3", "Audio" }, { ".wav", "Audio" }, { ".mp4", "Video" }, { ".mkv", "Video" }, { ".avi", "Video" },
            // Executables
            { ".exe", "Apps" }, { ".msi", "Apps" }, { ".lnk", "Apps" }, { ".bat", "Apps" }, { ".cmd", "Apps" }
        };

        public static string GetCategory(string extension)
        {
            var ext = extension.ToLower();
            if (ExtensionMap.TryGetValue(ext, out var category))
            {
                return category;
            }
            return "Others";
        }
    }
}
