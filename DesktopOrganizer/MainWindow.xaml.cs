using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DesktopOrganizer.Controls;
using DesktopOrganizer.Core;
using DesktopOrganizer.Models;
using DesktopOrganizer.Services;
using DesktopOrganizer.Views;

namespace DesktopOrganizer
{
    public partial class MainWindow : Window
    {
        private readonly ConfigService _configService;
        private readonly FileService _fileService;
        private readonly LayoutService _layoutService;
        private readonly IconService _iconService;
        private readonly DesktopIconService _desktopIconService;
        private readonly ThemeService _themeService;
        private readonly AutomationService _automationService;
        private readonly SmartSortService _smartSortService;
        private bool _fencesVisible = true;

        public MainWindow()
        {
            InitializeComponent();
            
            _configService = new ConfigService();
            _fileService = new FileService();
            _layoutService = new LayoutService();
            _iconService = new IconService();
            _desktopIconService = new DesktopIconService();
            _themeService = new ThemeService();
            _automationService = new AutomationService(OnAutomationProfileSwitch);
            _smartSortService = new SmartSortService(_configService);
            
            // Start Smart Sorting Timer (Every 5 seconds)
            var sortTimer = new System.Windows.Threading.DispatcherTimer();
            sortTimer.Interval = TimeSpan.FromSeconds(5);
            sortTimer.Tick += (s, e) => _smartSortService.SortFiles();
            sortTimer.Start();
            
            // Add test automation rule (example)
            // _automationService.AddRule(new AutomationRule { ProcessName = "notepad", TargetProfileId = "work" });
            
            this.Loaded += Window_Loaded; // Changed from MainWindow_Loaded to Window_Loaded to match existing method name
            
            // Re-apply bottommost z-order on activation
            this.Activated += (s, e) => SendToBottom();
        }

        private void OnAutomationProfileSwitch(string profileId)
        {
            // Need to run on UI thread
            Dispatcher.Invoke(() => SetProfile(profileId));
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Keep window at bottom
            SendToBottom();
            // The Activated event subscription is now in the constructor, so this line is redundant.
            // this.Activated += (s, args) => SendToBottom(); 

            // Initialize Profiles
            EnsureProfiles();
            
            // Bind Profile Selector
            ProfileSelector.ItemsSource = _configService.Config.Profiles;
            ProfileSelector.DisplayMemberPath = "Name";
            ProfileSelector.SelectedValuePath = "Id";
            ProfileSelector.SelectedValue = _configService.Config.CurrentProfileId;

            // Restore ControlBar Position
            if (_configService.Config.ControlBarX.HasValue && _configService.Config.ControlBarY.HasValue)
            {
                Canvas.SetLeft(ControlBar, _configService.Config.ControlBarX.Value);
                Canvas.SetTop(ControlBar, _configService.Config.ControlBarY.Value);
            }
            else
            {
                // Default position (bottom center-ish)
                Canvas.SetLeft(ControlBar, (SystemParameters.PrimaryScreenWidth / 2) - 150);
                Canvas.SetTop(ControlBar, SystemParameters.PrimaryScreenHeight - 100);
            }
            
            // Checks for first run/setup...
            // Check for first run
            if (_configService.Config.IsFirstRun)
            {
                var wizard = new SetupWizardWindow();
                var result = wizard.ShowDialog();
                
                if (result == true)
                {
                    _configService.Config.StartWithWindows = wizard.StartWithWindows;
                    _configService.MarkFirstRunComplete();
                    
                    if (wizard.AutoOrganize)
                    {
                        CreateDefaultFences();
                    }
                }
            }
            
            // Load saved fences
            LoadFences();
            
            // Apply Profile visibility
            SetProfile(_configService.Config.CurrentProfileId);
            
            // Hide real desktop icons
            _desktopIconService.HideDesktopIcons();
            
            // Update monitor config
            _configService.Config.CurrentMonitorConfigHash = _layoutService.GetCurrentMonitorConfigHash();
            _configService.Save();
        }

        private void EnsureProfiles()
        {
            if (_configService.Config.Profiles.Count == 0)
            {
                var defaultProfile = Profile.CreateDefault(); // "Default" tag
                defaultProfile.IncludedTags.Add("Work");
                defaultProfile.IncludedTags.Add("Gaming");
                defaultProfile.ThemeId = "dark"; // Explicitly set default
                
                var gamingProfile = new Profile 
                { 
                    Id = "gaming", 
                    Name = "Gaming", 
                    ThemeId = "neon", // Use Neon for Gaming
                    IncludedTags = new List<string> { "Gaming" } // Focus
                };
                
                var workProfile = new Profile 
                { 
                    Id = "work", 
                    Name = "Work", 
                    ThemeId = "forest", 
                    IncludedTags = new List<string> { "Work" }
                };
                
                _configService.Config.Profiles.Add(defaultProfile);
                _configService.Config.Profiles.Add(gamingProfile);
                _configService.Config.Profiles.Add(workProfile);
                _configService.Save();
            }
        }

        public void SetProfile(string profileId)
        {
            var profile = _configService.Config.Profiles.FirstOrDefault(p => p.Id == profileId);
            if (profile == null) return;
            
            // Save current positions for the OLD profile
            var oldProfileId = _configService.Config.CurrentProfileId;
            foreach (var child in FencesCanvas.Children)
            {
                if (child is FenceControl fence && fence.Config != null)
                {
                    if (!fence.Config.ProfilePositions.ContainsKey(oldProfileId))
                    {
                        fence.Config.ProfilePositions[oldProfileId] = new Point(fence.Config.X, fence.Config.Y);
                    }
                    else
                    {
                        fence.Config.ProfilePositions[oldProfileId] = new Point(fence.Config.X, fence.Config.Y);
                    }
                }
            }

            _configService.Config.CurrentProfileId = profileId;
            _configService.Save();

            foreach (var child in FencesCanvas.Children)
            {
                if (child is FenceControl fence)
                {
                    bool isVisible = fence.Config.Tags.Any(t => profile.IncludedTags.Contains(t));
                    fence.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
                    
                    // Restore positions for the NEW profile (if available)
                    if (fence.Config.ProfilePositions.TryGetValue(profileId, out Point pos))
                    {
                        fence.Config.X = pos.X;
                        fence.Config.Y = pos.Y;
                        // Force visual update
                        Canvas.SetLeft(fence, pos.X);
                        Canvas.SetTop(fence, pos.Y);
                    }
                }
            }
            
            // Apply Theme
            var theme = _themeService.GetThemeById(profile.ThemeId);
            _themeService.ApplyTheme(theme);
            
            // Apply Wallpaper
            _automationService.SetWallpaper(profile.WallpaperPath);
        }

        private void ProfileSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProfileSelector.SelectedValue is string profileId)
            {
                SetProfile(profileId);
            }
        }

        #region Native Integration
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        static readonly IntPtr HWND_BOTTOM = new IntPtr(1);
        const uint SWP_NOSIZE = 0x0001;
        const uint SWP_NOMOVE = 0x0002;
        const uint SWP_NOACTIVATE = 0x0010;

        private void SendToBottom()
        {
            var interopHelper = new System.Windows.Interop.WindowInteropHelper(this);
            SetWindowPos(interopHelper.Handle, HWND_BOTTOM, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }
        #endregion

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SaveFences();
            // Restore real desktop icons
            _desktopIconService.ShowDesktopIcons();
        }

        private void Window_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Double-click on empty area to hide/show fences
            if (e.OriginalSource == FencesCanvas || e.OriginalSource == RootGrid)
            {
                _fencesVisible = !_fencesVisible;
                FencesCanvas.Visibility = _fencesVisible ? Visibility.Visible : Visibility.Collapsed;
                ControlBar.Visibility = _fencesVisible ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void CreateDefaultFences()
        {
            var items = _fileService.GetDesktopItems();
            var categories = items.GroupBy(i => i.Category).ToDictionary(g => g.Key, g => g.ToList());

            double x = 50, y = 50;
            foreach (var category in categories)
            {
                var fence = new BoxConfig
                {
                    Title = category.Key,
                    X = x,
                    Y = y,
                    Width = 280,
                    Height = 220,
                    Category = category.Key
                };
                
                _configService.Config.Fences.Add(fence);
                AddFenceToCanvas(fence);
                
                x += 310;
                if (x > ActualWidth - 300)
                {
                    x = 50;
                    y += 250;
                }
            }
            
            _configService.Save();
        }

        private void LoadFences()
        {
            FencesCanvas.Children.Clear();
            foreach (var fenceConfig in _configService.Config.Fences)
            {
                // Migration: Ensure PortalPath is on the first tab if legacy config
                if (fenceConfig.IsPortal && !string.IsNullOrEmpty(fenceConfig.PortalPath))
                {
                    if (fenceConfig.Tabs.Count > 0 && string.IsNullOrEmpty(fenceConfig.Tabs[0].PortalPath))
                    {
                         fenceConfig.Tabs[0].PortalPath = fenceConfig.PortalPath;
                         fenceConfig.Tabs[0].Name = System.IO.Path.GetFileName(fenceConfig.PortalPath);
                    }
                }

                AddFenceToCanvas(fenceConfig);
            }
        }

        private void AddFenceToCanvas(BoxConfig config)
        {
            var fence = new FenceControl { Config = config };
             
            fence.SettingsRequested += Fence_SettingsRequested;
            fence.ConfigChanged += Fence_ConfigChanged;
            fence.TabChanged += Fence_TabChanged;
            fence.ItemDropped += Fence_ItemDropped;
            fence.FenceDeleted += Fence_FenceDeleted;
            
            // Apply global font settings
            fence.IconFontFamily = _configService.Config.IconFontFamily;
            fence.IconFontSize = _configService.Config.IconFontSize;
            
            Canvas.SetLeft(fence, config.X);
            Canvas.SetTop(fence, config.Y);
            fence.Width = config.Width;
            fence.Height = config.Height;
            
            FencesCanvas.Children.Add(fence);
            
            RefreshFenceItems(fence);
        }

        private void RefreshFenceItems(FenceControl fence)
        {
            var config = fence.Config;
            List<DesktopItem> items = new();

            if (config.IsPortal)
            {
                // Portal Fence: Content based on Active Tab's PortalPath
                if (config.Tabs.Count > config.ActiveTabIndex)
                {
                    var tab = config.Tabs[config.ActiveTabIndex];
                    if (!string.IsNullOrEmpty(tab.PortalPath) && System.IO.Directory.Exists(tab.PortalPath))
                    {
                        items = LoadFilesFromFolder(tab.PortalPath);
                    }
                }
            }
            else
            {
                // Regular Icon Fence
                var allItems = _fileService.GetDesktopItems();
                
                if (!string.IsNullOrEmpty(config.Category) && config.ActiveTabIndex == 0)
                {
                    // Category Fence (First Tab only)
                    items = allItems.Where(i => i.Category == config.Category).ToList();
                }
                else
                {
                    // Manual / Tabbed Fence (or additional tabs in Category fence)
                    // Get items for active tab
                    if (config.Tabs.Count > config.ActiveTabIndex)
                    {
                        var tab = config.Tabs[config.ActiveTabIndex];
                        items = allItems.Where(i => tab.ItemPaths.Contains(i.FilePath)).ToList();
                    }
                }
            }

            if (items.Count > 0)
            {
                foreach (var item in items)
                {
                    item.IconSource = _iconService.GetIcon(item.FilePath);
                }
            }
            fence.Items = items;
        }

        private void Fence_TabChanged(object? sender, int index)
        {
            if (sender is FenceControl fence)
            {
                RefreshFenceItems(fence);
            }
        }

        private void Fence_ItemDropped(object? sender, DesktopItem item)
        {
            if (sender is FenceControl fence)
            {
                 var config = fence.Config;
                 // Allow drop if it's a Manual Fence, OR if we are on a secondary tab of a Category Fence
                 if (!config.IsPortal) 
                 {
                     bool isManualDropAllowed = string.IsNullOrEmpty(config.Category) || config.ActiveTabIndex > 0;
                     
                     if (isManualDropAllowed && config.Tabs.Count > config.ActiveTabIndex)
                     {
                         var tab = config.Tabs[config.ActiveTabIndex];
                         if (!tab.ItemPaths.Contains(item.FilePath))
                         {
                             tab.ItemPaths.Add(item.FilePath);
                             _configService.Save();
                             RefreshFenceItems(fence);
                         }
                     }
                 }
            }
        }

        private void Fence_FenceDeleted(object? sender, BoxConfig config)
        {
            if (_configService.Config.Fences.Contains(config))
            {
                _configService.Config.Fences.Remove(config);
                _configService.Save();
            }
        }

        private List<DesktopItem> LoadFilesFromFolder(string folderPath)
        {
            var items = new List<DesktopItem>();
            try
            {
                foreach (var file in System.IO.Directory.GetFiles(folderPath))
                {
                    var info = new System.IO.FileInfo(file);
                    items.Add(new DesktopItem
                    {
                        Name = System.IO.Path.GetFileNameWithoutExtension(file),
                        FilePath = file,
                        Type = info.Extension.ToLower() == ".lnk" ? ItemType.Shortcut : ItemType.File,
                        Extension = info.Extension,
                        Size = info.Length,
                        DateCreated = info.CreationTime,
                        Category = Core.SmartSorter.GetCategory(info.Extension)
                    });
                }
                foreach (var dir in System.IO.Directory.GetDirectories(folderPath))
                {
                    var dirInfo = new System.IO.DirectoryInfo(dir);
                    items.Add(new DesktopItem
                    {
                        Name = dirInfo.Name,
                        FilePath = dir,
                        Type = ItemType.Folder,
                        DateCreated = dirInfo.CreationTime,
                        Category = "Folders"
                    });
                }
            }
            catch { }
            return items;
        }

        private void Fence_SettingsRequested(object? sender, BoxConfig config)
        {
            var settingsWindow = new HubSettingsWindow(config);
            settingsWindow.Owner = this;
            
            if (settingsWindow.ShowDialog() == true)
            {
                // Apply changes from the settings window
                var updatedConfig = settingsWindow.Config;
                config.Title = updatedConfig.Title;
                config.BackgroundColor = updatedConfig.BackgroundColor;
                config.Opacity = updatedConfig.Opacity;
                config.UseAcrylicBlur = updatedConfig.UseAcrylicBlur;
                config.EnableIconTint = updatedConfig.EnableIconTint;
                config.IconTintColor = updatedConfig.IconTintColor;
                
                // Fix: Sync Tags!
                config.Tags.Clear();
                foreach (var tag in updatedConfig.Tags)
                {
                    config.Tags.Add(tag);
                }
                
                // Sync Smart Rules
                config.FileRules.Clear();
                foreach (var r in updatedConfig.FileRules)
                {
                    config.FileRules.Add(r);
                }
                config.IsSmartHub = updatedConfig.IsSmartHub;
                
                // Refresh the fence
                if (sender is FenceControl fence)
                {
                    fence.Config = config; // Trigger update
                }
                
                _configService.Save();
                
                // Re-apply profile visibility now that tags might have changed
                SetProfile(_configService.Config.CurrentProfileId);
            }
        }

        private void Fence_ConfigChanged(object? sender, BoxConfig config)
        {
            _configService.Save();
        }

        private void SaveFences()
        {
            // Update positions from canvas
            foreach (var child in FencesCanvas.Children)
            {
                if (child is FenceControl fence && fence.Config != null)
                {
                    fence.Config.X = Canvas.GetLeft(fence);
                    fence.Config.Y = Canvas.GetTop(fence);
                    fence.Config.Width = fence.Width;
                    fence.Config.Height = fence.Height;
                }
            }
            _configService.Save();
        }

        private void AddFence_Click(object sender, RoutedEventArgs e)
        {
            var config = new BoxConfig
            {
                Title = "New Hub",
                X = 100,
                Y = 100
            };
            
            // Fix: Add tags from current profile so it stays visible
            var currentProfileId = _configService.Config.CurrentProfileId;
            var currentProfile = _configService.Config.Profiles.FirstOrDefault(p => p.Id == currentProfileId);
            if (currentProfile != null && currentProfile.IncludedTags.Count > 0)
            {
               config.Tags.Clear();
               foreach (var tag in currentProfile.IncludedTags)
               {
                   config.Tags.Add(tag);
               }
            }

            _configService.Config.Fences.Add(config);
            AddFenceToCanvas(config);
            _configService.Save();
        }

        private void AddPortal_Click(object sender, RoutedEventArgs e)
        {
            using var dialog = new System.Windows.Forms.FolderBrowserDialog();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var config = new BoxConfig
                {
                    Title = System.IO.Path.GetFileName(dialog.SelectedPath),
                    X = 100,
                    Y = 100,
                    IsPortal = true,
                    PortalPath = dialog.SelectedPath // Keep for legacy
                };
                // Set first tab
                config.Tabs[0].PortalPath = dialog.SelectedPath;
                config.Tabs[0].Name = System.IO.Path.GetFileName(dialog.SelectedPath);
                
                // Fix: Add tags from current profile so it stays visible
                var currentProfileId = _configService.Config.CurrentProfileId;
                var currentProfile = _configService.Config.Profiles.FirstOrDefault(p => p.Id == currentProfileId);
                if (currentProfile != null && currentProfile.IncludedTags.Count > 0)
                {
                   config.Tags.Clear();
                   foreach (var tag in currentProfile.IncludedTags)
                   {
                       config.Tags.Add(tag);
                   }
                }
                
                _configService.Config.Fences.Add(config);
                AddFenceToCanvas(config);
                _configService.Save();
            }
        }

        private void AutoOrganize_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("This will reorganize all fences. Continue?", "Auto-Organize", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                _configService.Config.Fences.Clear();
                FencesCanvas.Children.Clear();
                CreateDefaultFences();
            }
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new GlobalSettingsWindow(_configService, _themeService, _automationService);
            settingsWindow.Owner = this;
            
            if (settingsWindow.ShowDialog() == true && settingsWindow.SettingsChanged)
            {
                // Apply global settings (fonts, etc) to all fences
                ApplyGlobalSettings();
            }
        }

        private void ApplyGlobalSettings()
        {
            foreach (var child in FencesCanvas.Children)
            {
                if (child is FenceControl fence)
                {
                    fence.IconFontFamily = _configService.Config.IconFontFamily;
                    fence.IconFontSize = _configService.Config.IconFontSize;
                }
            }
            
            // Also handle double-click setting update if needed
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            SaveFences();
            System.Windows.Application.Current.Shutdown();
        }

        #region Control Bar Drag and Auto-Hide
        private Point _controlBarDragStart;
        private bool _isControlBarDragging;

        private void ControlBarDrag_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _isControlBarDragging = true;
            _controlBarDragStart = e.GetPosition(ControlBarCanvas);
            ((UIElement)sender).CaptureMouse();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_isControlBarDragging)
            {
                var current = e.GetPosition(ControlBarCanvas);
                var newLeft = Canvas.GetLeft(ControlBar) + (current.X - _controlBarDragStart.X);
                var newTop = Canvas.GetTop(ControlBar) + (current.Y - _controlBarDragStart.Y);

                // Clamp to screen
                newLeft = Math.Max(0, Math.Min(newLeft, ControlBarCanvas.ActualWidth - ControlBar.ActualWidth));
                newTop = Math.Max(0, Math.Min(newTop, ControlBarCanvas.ActualHeight - ControlBar.ActualHeight));

                Canvas.SetLeft(ControlBar, newLeft);
                Canvas.SetTop(ControlBar, newTop);
                _controlBarDragStart = current;
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (_isControlBarDragging)
            {
                _isControlBarDragging = false;
                Mouse.Capture(null);

                // Save Position
                _configService.Config.ControlBarX = Canvas.GetLeft(ControlBar);
                _configService.Config.ControlBarY = Canvas.GetTop(ControlBar);
                _configService.Save();
            }
            base.OnMouseLeftButtonUp(e);
        }

        private void ControlBar_MouseEnter(object sender, MouseEventArgs e)
        {
            ControlBar.Opacity = 1.0;
        }

        private void ControlBar_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!_isControlBarDragging)
            {
                ControlBar.Opacity = 0.25;
            }
        }
        #endregion
    }
}