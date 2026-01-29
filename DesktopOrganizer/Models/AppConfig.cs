using System.Collections.Generic;

namespace DesktopOrganizer.Models
{
    public class MonitorLayout
    {
        public string MonitorId { get; set; } = "";
        public int Width { get; set; }
        public int Height { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class AppConfig
    {
        public bool IsFirstRun { get; set; } = true;
        public bool DoubleClickToHide { get; set; } = true;
        public bool StartWithWindows { get; set; } = false;
        public bool StartMinimized { get; set; } = true;
        
        // Font settings for icon labels
        public string IconFontFamily { get; set; } = "Segoe UI";
        public double IconFontSize { get; set; } = 10;
        
        // Layout per monitor configuration
        public string CurrentMonitorConfigHash { get; set; } = "";
        public Dictionary<string, List<BoxConfig>> LayoutsByMonitorConfig { get; set; } = new();
        
        // Current active fences (for single-monitor or default)
        // Current active fences (for single-monitor or default)
        public List<BoxConfig> Fences { get; set; } = new();

        // Profiles System
        public string CurrentProfileId { get; set; } = "default";
        public List<Profile> Profiles { get; set; } = new();

        // Control Bar Position
        public double? ControlBarX { get; set; }
        public double? ControlBarY { get; set; }
    }
}
