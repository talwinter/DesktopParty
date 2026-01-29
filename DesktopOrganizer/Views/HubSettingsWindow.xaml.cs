using System.Windows;
using System.Windows.Controls;
using DesktopOrganizer.Models;

namespace DesktopOrganizer.Views
{
    public partial class HubSettingsWindow : Window
    {
        public BoxConfig Config { get; private set; }

        public HubSettingsWindow(BoxConfig config)
        {
            InitializeComponent();
            
            // Clone config so we can cancel
            Config = new BoxConfig
            {
                Id = config.Id,
                Title = config.Title,
                X = config.X,
                Y = config.Y,
                Width = config.Width,
                Height = config.Height,
                BackgroundColor = config.BackgroundColor,
                Opacity = config.Opacity,
                UseAcrylicBlur = config.UseAcrylicBlur,
                EnableIconTint = config.EnableIconTint,
                IconTintColor = config.IconTintColor,
                Category = config.Category,
                IsPortal = config.IsPortal,
                PortalPath = config.PortalPath,
                Tags = new System.Collections.Generic.List<string>(config.Tags)
            };
            
            DataContext = Config;
            
            // Show portal path for portal fences
            if (Config.IsPortal && !string.IsNullOrEmpty(Config.PortalPath))
            {
                PortalPathPanel.Visibility = Visibility.Visible;
            }
            TagsTextBox.Text = string.Join(", ", Config.Tags);
            RulesTextBox.Text = string.Join(", ", Config.FileRules); 
            
            // Only show rules for Portal Fences (can only move files to folders)
            // Only show rules for Portal Fences (can only move files to folders)
            if (!Config.IsPortal)
            {
                RulesTextBox.IsEnabled = false;
                RulesTextBox.Text = "Only available for Folder Hubs";
                RulesTextBox.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        private void PresetColor_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string color)
            {
                Config.BackgroundColor = color;
                ColorTextBox.Text = color;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var tags = TagsTextBox.Text.Split(',', System.StringSplitOptions.RemoveEmptyEntries);
            Config.Tags.Clear();
            foreach (var t in tags) Config.Tags.Add(t.Trim());
            
            // Save Smart Rules
            if (Config.IsPortal)
            {
                var rules = RulesTextBox.Text.Split(',', System.StringSplitOptions.RemoveEmptyEntries);
                Config.FileRules.Clear();
                foreach (var r in rules) Config.FileRules.Add(r.Trim());
                
                Config.IsSmartHub = Config.FileRules.Count > 0;
            }
            
            DialogResult = true;
            Close();
        }
    }
}
