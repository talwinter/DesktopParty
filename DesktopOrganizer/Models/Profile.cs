using System.Collections.Generic;

namespace DesktopOrganizer.Models
{
    public class Profile
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string ThemeId { get; set; } = "Default";
        public string WallpaperPath { get; set; } // Path to image file
        public List<string> IncludedTags { get; set; } = new();

        public static Profile CreateDefault()
        {
            return new Profile 
            { 
                Id = "default", 
                Name = "Default", 
                ThemeId = "Default",
                IncludedTags = new List<string> { "Default" } 
            };
        }
    }
}
