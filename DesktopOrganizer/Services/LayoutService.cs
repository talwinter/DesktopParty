using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace DesktopOrganizer.Services
{
    public class LayoutService
    {
        public string GetCurrentMonitorConfigHash()
        {
            var screens = Screen.AllScreens
                .OrderBy(s => s.Bounds.X)
                .ThenBy(s => s.Bounds.Y)
                .Select(s => $"{s.DeviceName}_{s.Bounds.Width}x{s.Bounds.Height}_{s.Bounds.X},{s.Bounds.Y}")
                .ToList();
            
            var configString = string.Join("|", screens);
            
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(configString));
            return Convert.ToBase64String(bytes).Substring(0, 16);
        }

        public List<Models.MonitorLayout> GetMonitorLayouts()
        {
            return Screen.AllScreens
                .Select(s => new Models.MonitorLayout
                {
                    MonitorId = s.DeviceName,
                    Width = s.Bounds.Width,
                    Height = s.Bounds.Height,
                    X = s.Bounds.X,
                    Y = s.Bounds.Y
                })
                .ToList();
        }

        public System.Drawing.Rectangle GetPrimaryMonitorBounds()
        {
            return Screen.PrimaryScreen?.Bounds ?? new System.Drawing.Rectangle(0, 0, 1920, 1080);
        }
    }
}
