using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using DesktopOrganizer.Models;
using DesktopOrganizer.Services;

namespace DesktopOrganizer.Views
{
    public partial class GlobalSettingsWindow : Window
    {
        private readonly ConfigService _configService;
        private readonly ThemeService _themeService;
        private readonly AutomationService _automationService;
        public bool SettingsChanged { get; private set; }
        
        private Profile _originalSelectedProfile;

        public GlobalSettingsWindow(ConfigService configService, ThemeService themeService, AutomationService automationService)
        {
            InitializeComponent();
            _configService = configService;
            _themeService = themeService;
            _automationService = automationService;
            
            LoadSettings();
            LoadProfiles();
            LoadAutomationRules();
            
            // General Tab Events
            FontFamilyCombo.SelectionChanged += (s, e) => UpdatePreview();
            FontSizeSlider.ValueChanged += (s, e) => UpdatePreview();
        }

        private void LoadSettings()
        {
            var config = _configService.Config;
            
            // Font Family
            foreach (ComboBoxItem item in FontFamilyCombo.Items)
            {
                if (item.Content.ToString() == config.IconFontFamily)
                {
                    item.IsSelected = true;
                    break;
                }
            }
            
            // Font Size
            FontSizeSlider.Value = config.IconFontSize;
            
            // Options
            DoubleClickHideCheck.IsChecked = config.DoubleClickToHide;
            StartWithWindowsCheck.IsChecked = config.StartWithWindows;
            
            UpdatePreview();
        }

        private void LoadProfiles()
        {
            ProfilesList.ItemsSource = null;
            ProfilesList.ItemsSource = _configService.Config.Profiles;
            
            ThemeCombo.ItemsSource = _themeService.GetAvailableThemes();
        }

        private void LoadAutomationRules()
        {
            // Bind Profile Dropdown
            ProfileColumn.ItemsSource = _configService.Config.Profiles;

            // For MVP, binding directly to the list. 
            // In a robust app, we'd use ObservableCollection or a wrapper.
            // Since AutomationService exposes a List, we bind to it.
            RulesGrid.ItemsSource = null;
            RulesGrid.ItemsSource = _automationService.GetRules();
        }

        private void UpdatePreview()
        {
            if (FontFamilyCombo.SelectedItem is ComboBoxItem selected)
            {
                try
                {
                    PreviewText.FontFamily = new System.Windows.Media.FontFamily(selected.Content.ToString());
                    PreviewText.FontSize = FontSizeSlider.Value;
                }
                catch { }
            }
        }

        #region Profile Management
        private void ProfilesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProfilesList.SelectedItem is Profile profile)
            {
                ProfileDetailsPanel.Visibility = Visibility.Visible;
                ProfileNameBox.Text = profile.Name;
                ThemeCombo.SelectedValue = profile.ThemeId;
                WallpaperPathBox.Text = profile.WallpaperPath;
                _originalSelectedProfile = profile;
            }
            else
            {
                ProfileDetailsPanel.Visibility = Visibility.Hidden;
                _originalSelectedProfile = null;
            }
        }

        private void AddProfile_Click(object sender, RoutedEventArgs e)
        {
            var newProfile = new Profile 
            { 
                Id = System.Guid.NewGuid().ToString().Substring(0, 8), 
                Name = "New Profile",
                ThemeId = "dark"
            };
            _configService.Config.Profiles.Add(newProfile);
            LoadProfiles(); // Refresh
            ProfilesList.SelectedItem = newProfile;
        }

        private void BrowseWallpaper_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (dlg.ShowDialog() == true)
            {
                WallpaperPathBox.Text = dlg.FileName;
            }
        }
        
        private void SetActiveProfile_Click(object sender, RoutedEventArgs e)
        {
            if (_originalSelectedProfile != null)
            {
                _configService.Config.CurrentProfileId = _originalSelectedProfile.Id;
                SettingsChanged = true; // Will trigger ApplyProfile on close
                MessageBox.Show($"Active profile set to: {_originalSelectedProfile.Name}", "Success");
            }
        }

        #endregion

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var config = _configService.Config;
            
            // Save General
            if (FontFamilyCombo.SelectedItem is ComboBoxItem selected)
                config.IconFontFamily = selected.Content.ToString();
            
            config.IconFontSize = FontSizeSlider.Value;
            config.DoubleClickToHide = DoubleClickHideCheck.IsChecked ?? true;
            config.StartWithWindows = StartWithWindowsCheck.IsChecked ?? false;
            
            // Save currently edited profile details
            if (_originalSelectedProfile != null)
            {
                _originalSelectedProfile.Name = ProfileNameBox.Text;
                _originalSelectedProfile.ThemeId = ThemeCombo.SelectedValue?.ToString() ?? "dark";
                _originalSelectedProfile.WallpaperPath = WallpaperPathBox.Text;
            }
            
            // Save logic
            _configService.Save();
            
            // Note: AutomationService rules are references, so editing in DataGrid updates them directly.
            // We just need to make sure we persist them if we were saving them to disk (which we aren't yet in this MVP, they are hardcoded/in-memory).
            // Actually, we should save AutomationRules to AppConfig or a separate file.
            // For this quick iteration, they are in-memory only in AutomationService, but we should probably expose saving.
            // Let's assume AutomationService saves them or they are part of Config? 
            // Currently AutomationService has its own list. We should move that to ConfigService later for persistence.
            
            SettingsChanged = true;
            DialogResult = true;
            Close();
        }
    }
}
