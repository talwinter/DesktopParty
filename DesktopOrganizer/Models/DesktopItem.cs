using System;

namespace DesktopOrganizer.Models
{
    public enum ItemType
    {
        File,
        Folder,
        Shortcut
    }

    public class DesktopItem
    {
        public string Name { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public ItemType Type { get; set; }
        public DateTime DateCreated { get; set; }
        public long Size { get; set; } // Bytes
        public string Extension { get; set; } = string.Empty;
        public string Category { get; set; } = "Others";
        
        // For UI binding - populated at runtime
        public System.Windows.Media.ImageSource? IconSource { get; set; }
    }
}
