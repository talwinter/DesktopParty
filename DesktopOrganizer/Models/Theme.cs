using System.Windows.Media;
using Color = System.Windows.Media.Color;

namespace DesktopOrganizer.Models
{
    public class Theme
    {
        public string Id { get; set; }
        public string Name { get; set; }
        
        // Window/Global Settings
        public Color WindowBackgroundColor { get; set; } = Colors.Transparent;
        
        // Hub/Fence Styles
        public Color FenceBackgroundColor { get; set; } = Color.FromArgb(0xCC, 0x1E, 0x1E, 0x1E); // Default Dark
        public Color FenceBorderColor { get; set; } = Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF);
        public double FenceOpacity { get; set; } = 0.8;
        public Color FenceTitleColor { get; set; } = Colors.White;
        
        // Control Bar Styles
        public Color ControlBarBackgroundColor { get; set; } = Color.FromArgb(0xDD, 0x10, 0x10, 0x18);
        public Color ControlBarIconColor { get; set; } = Colors.White;

        // Special Effects (Future)
        public string BackgroundEffect { get; set; } // e.g., "Particles", "Snow"

        public static Theme CreateDefault()
        {
             return new Theme 
             { 
                 Id = "dark", 
                 Name = "Default Dark" 
             };
        }

        public static Theme CreateNeon()
        {
            return new Theme
            {
                Id = "neon",
                Name = "Cyberpunk Neon",
                FenceBackgroundColor = Color.FromArgb(0xCC, 0x05, 0x05, 0x10), // Deep Blue/Black
                FenceBorderColor = Color.FromArgb(0xFF, 0x00, 0xFF, 0xFF), // Cyan Border
                FenceTitleColor = Color.FromArgb(0xFF, 0xFF, 0x00, 0xFF), // Magenta Text
                ControlBarBackgroundColor = Color.FromArgb(0xEE, 0x00, 0x00, 0x00),
                ControlBarIconColor = Color.FromArgb(0xFF, 0x00, 0xFF, 0xFF)
            };
        }
    }
}
