using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DesktopOrganizer.Models
{
    public class FenceTab : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private string _id = Guid.NewGuid().ToString();
        public string Id { get => _id; set { if (_id != value) { _id = value; OnPropertyChanged(); } } }

        private string _name = "Tab 1";
        public string Name { get => _name; set { if (_name != value) { _name = value; OnPropertyChanged(); } } }

        private List<string> _itemPaths = new();
        public List<string> ItemPaths { get => _itemPaths; set { if (_itemPaths != value) { _itemPaths = value; OnPropertyChanged(); } } }

        private string _portalPath = "";
        public string PortalPath { get => _portalPath; set { if (_portalPath != value) { _portalPath = value; OnPropertyChanged(); } } }

    }

    public class BoxConfig : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        private string _id = Guid.NewGuid().ToString();
        public string Id { get => _id; set => SetField(ref _id, value); }

        private List<string> _tags = new() { "Default" };
        public List<string> Tags { get => _tags; set => SetField(ref _tags, value); }

        private string _title = "New Fence";
        public string Title { get => _title; set => SetField(ref _title, value); }
        
        private double _x = 100;
        public double X { get => _x; set => SetField(ref _x, value); }

        private double _y = 100;
        public double Y { get => _y; set => SetField(ref _y, value); }

        private double _width = 300;
        public double Width { get => _width; set => SetField(ref _width, value); }

        private double _height = 250;
        public double Height { get => _height; set => SetField(ref _height, value); }
        
        private string _backgroundColor = "#1A1A2E";
        public string BackgroundColor { get => _backgroundColor; set => SetField(ref _backgroundColor, value); }

        private double _opacity = 0.85;
        public double Opacity { get => _opacity; set => SetField(ref _opacity, value); }

        private bool _useAcrylicBlur = true;
        public bool UseAcrylicBlur { get => _useAcrylicBlur; set => SetField(ref _useAcrylicBlur, value); }
        
        private bool _enableIconTint;
        public bool EnableIconTint { get => _enableIconTint; set => SetField(ref _enableIconTint, value); }

        private string _iconTintColor = "#FFFFFF";
        public string IconTintColor { get => _iconTintColor; set => SetField(ref _iconTintColor, value); }
        
        private ObservableCollection<string> _filterExtensions = new();
        public ObservableCollection<string> FilterExtensions { get => _filterExtensions; set => SetField(ref _filterExtensions, value); }

        private string _category = "";
        public string Category { get => _category; set => SetField(ref _category, value); }
        
        private ObservableCollection<FenceTab> _tabs = new() { new FenceTab() };
        public ObservableCollection<FenceTab> Tabs { get => _tabs; set => SetField(ref _tabs, value); }

        private int _activeTabIndex;
        public int ActiveTabIndex { get => _activeTabIndex; set => SetField(ref _activeTabIndex, value); }
        
        private bool _isPortal;
        public bool IsPortal { get => _isPortal; set => SetField(ref _isPortal, value); }

        private string _portalPath = "";
        public string PortalPath { get => _portalPath; set => SetField(ref _portalPath, value); }
        
        private bool _isCollapsed;
        public bool IsCollapsed { get => _isCollapsed; set => SetField(ref _isCollapsed, value); }
        
        // Dictionary to store X,Y for each profile (Key = ProfileId, Value = Point)
        private Dictionary<string, System.Windows.Point> _profilePositions = new();
        public Dictionary<string, System.Windows.Point> ProfilePositions { get => _profilePositions; set => SetField(ref _profilePositions, value); }
        
        // Smart Hub Rules (Tier 1)
        private ObservableCollection<string> _fileRules = new();
        public ObservableCollection<string> FileRules { get => _fileRules; set => SetField(ref _fileRules, value); }
        
        private bool _isSmartHub;
        public bool IsSmartHub { get => _isSmartHub; set => SetField(ref _isSmartHub, value); }
        
        // Items excluded from this fence (e.g. moved out of a Category fence)
        private ObservableCollection<string> _excludedItems = new();
        public ObservableCollection<string> ExcludedItems { get => _excludedItems; set => SetField(ref _excludedItems, value); }
    }
}
