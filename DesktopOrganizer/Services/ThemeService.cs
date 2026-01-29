using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Color = System.Windows.Media.Color;
using DesktopOrganizer.Models;

namespace DesktopOrganizer.Services
{
    public class ThemeService
    {
        private List<Theme> _themes;

        public ThemeService()
        {
            _themes = new List<Theme>
            {
                Theme.CreateDefault(),
                Theme.CreateNeon(),
                new Theme 
                { 
                    Id = "forest", 
                    Name = "Forest Zen",
                    FenceBackgroundColor = Color.FromArgb(0xCC, 0x0A, 0x20, 0x0A), 
                    FenceBorderColor = Color.FromArgb(0x55, 0x50, 0xFF, 0x50),
                    FenceTitleColor = Color.FromArgb(0xFF, 0xEE, 0xFF, 0xEE)
                },
                new Theme 
                { 
                    Id = "glass", 
                    Name = "Clean Glass",
                    FenceBackgroundColor = Color.FromArgb(0x66, 0xFF, 0xFF, 0xFF), 
                    FenceBorderColor = Color.FromArgb(0x44, 0x00, 0x00, 0x00),
                    FenceTitleColor = Colors.Black,
                    ControlBarBackgroundColor = Color.FromArgb(0xAA, 0xFF, 0xFF, 0xFF),
                    ControlBarIconColor = Colors.Black
                }
            };
        }

        public List<Theme> GetAvailableThemes()
        {
            return _themes;
        }

        public Theme GetThemeById(string id)
        {
            return _themes.FirstOrDefault(t => t.Id == id) ?? _themes.First();
        }

        public void ApplyTheme(Theme theme)
        {
            if (theme == null) return;

            // Update App Resources so UI updates automatically
            // Update App Resources so UI updates automatically
            System.Windows.Application.Current.Resources["ThemeFenceBackground"] = new SolidColorBrush(theme.FenceBackgroundColor);
            System.Windows.Application.Current.Resources["ThemeFenceBorder"] = new SolidColorBrush(theme.FenceBorderColor);
            System.Windows.Application.Current.Resources["ThemeFenceTitle"] = new SolidColorBrush(theme.FenceTitleColor);
            System.Windows.Application.Current.Resources["ThemeControlBarBackground"] = new SolidColorBrush(theme.ControlBarBackgroundColor);
            System.Windows.Application.Current.Resources["ThemeControlBarForeground"] = new SolidColorBrush(theme.ControlBarIconColor);
        }
    }
}
