using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using DesktopOrganizer.Models;
using DesktopOrganizer.Views;

namespace DesktopOrganizer.Controls
{
    // Event args for item drop with source tracking
    public class ItemDropEventArgs : EventArgs
    {
        public DesktopItem Item { get; }
        public string SourceFenceId { get; }
        public int SourceTabIndex { get; }

        public ItemDropEventArgs(DesktopItem item, string sourceFenceId, int sourceTabIndex)
        {
            Item = item;
            SourceFenceId = sourceFenceId;
            SourceTabIndex = sourceTabIndex;
        }
    }

    // Event args for dropping on a specific tab
    public class TabDropEventArgs : EventArgs
    {
        public DesktopItem Item { get; }
        public string SourceFenceId { get; }
        public int SourceTabIndex { get; }
        public int TargetTabIndex { get; }

        public TabDropEventArgs(DesktopItem item, string sourceFenceId, int sourceTabIndex, int targetTabIndex)
        {
            Item = item;
            SourceFenceId = sourceFenceId;
            SourceTabIndex = sourceTabIndex;
            TargetTabIndex = targetTabIndex;
        }
    }

    public partial class FenceControl : UserControl
    {
        public static readonly DependencyProperty ConfigProperty =
            DependencyProperty.Register("Config", typeof(BoxConfig), typeof(FenceControl), new PropertyMetadata(null, OnConfigChanged));

        public static readonly DependencyProperty ItemsProperty =
            DependencyProperty.Register("Items", typeof(System.Collections.IEnumerable), typeof(FenceControl), new PropertyMetadata(null, OnItemsChanged));

        public static readonly DependencyProperty IconFontFamilyProperty =
            DependencyProperty.Register("IconFontFamily", typeof(string), typeof(FenceControl), new PropertyMetadata("Segoe UI"));

        public static readonly DependencyProperty IconFontSizeProperty =
            DependencyProperty.Register("IconFontSize", typeof(double), typeof(FenceControl), new PropertyMetadata(10.0));

        public BoxConfig Config
        {
            get => (BoxConfig)GetValue(ConfigProperty);
            set => SetValue(ConfigProperty, value);
        }

        public System.Collections.IEnumerable Items
        {
            get => (System.Collections.IEnumerable)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        public string IconFontFamily
        {
            get => (string)GetValue(IconFontFamilyProperty);
            set => SetValue(IconFontFamilyProperty, value);
        }

        public double IconFontSize
        {
            get => (double)GetValue(IconFontSizeProperty);
            set => SetValue(IconFontSizeProperty, value);
        }

        private Point _dragStart;
        private bool _isDragging;
        private DesktopItem? _draggedItem;

        public event EventHandler<BoxConfig>? SettingsRequested;
        public event EventHandler<BoxConfig>? ConfigChanged;
        public event EventHandler<ItemDropEventArgs>? ItemDropped;
        public event EventHandler<TabDropEventArgs>? ItemDroppedOnTab;
        public event EventHandler<DesktopItem>? ItemDeleted;
        public event EventHandler<string>? SearchQueryChanged;
        public event EventHandler<int>? TabChanged;

        public FenceControl()
        {
            InitializeComponent();
            
            // Context menu
            ContextMenu = new ContextMenu();
            var settingsItem = new MenuItem { Header = "⚙️ Fence Settings" };
            settingsItem.Click += (s, e) => SettingsRequested?.Invoke(this, Config);
            ContextMenu.Items.Add(settingsItem);

            var addTabItem = new MenuItem { Header = "➕ Add Tab", Name = "AddTabItem" };
            addTabItem.Click += AddTab_Click;
            ContextMenu.Items.Add(addTabItem);
            
            var renameTabItem = new MenuItem { Header = "✏️ Rename Tab" };
            renameTabItem.Click += RenameTab_Click;
            ContextMenu.Items.Add(renameTabItem);

            ContextMenu.Items.Add(new Separator());

            var deleteItem = new MenuItem { Header = "🗑️ Delete Hub" };
            deleteItem.Click += DeleteFence_Click;
            ContextMenu.Items.Add(deleteItem);

            ContextMenu.Opened += (s, e) =>
            {
                // Allow adding tabs to all hubs (standard and portal)
                addTabItem.Visibility = Config != null ? Visibility.Visible : Visibility.Collapsed;
                // Allow renaming if we have multiple tabs or it's a portal (to rename the folder label)
                renameTabItem.Visibility = (Config != null && (Config.IsPortal || Config.Tabs.Count > 1)) ? Visibility.Visible : Visibility.Collapsed;
            };
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (SearchBox.Visibility == Visibility.Visible)
            {
                SearchBox.Visibility = Visibility.Collapsed;
                SearchBox.Text = ""; // Clear search when closing
            }
            else
            {
                SearchBox.Visibility = Visibility.Visible;
                SearchBox.Focus();
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchQueryChanged?.Invoke(this, SearchBox.Text);
        }

        private static void OnConfigChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FenceControl fence)
            {
                if (e.OldValue is BoxConfig oldConfig)
                {
                    oldConfig.PropertyChanged -= fence.Config_PropertyChanged;
                }
                
                if (e.NewValue is BoxConfig newConfig)
                {
                    fence.DataContext = newConfig;
                    fence.UpdateVisuals();
                    newConfig.PropertyChanged += fence.Config_PropertyChanged;
                }
            }
        }

        private void Config_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(BoxConfig.ActiveTabIndex))
            {
                TabChanged?.Invoke(this, Config.ActiveTabIndex);
            }
            else if (e.PropertyName == nameof(BoxConfig.X) || e.PropertyName == nameof(BoxConfig.Y) || 
                     e.PropertyName == nameof(BoxConfig.Width) || e.PropertyName == nameof(BoxConfig.Height))
            {
                // Visuals update automatically via binding, but we might need to sync Canvas props if changed from outside
                UpdateVisuals();
                ConfigChanged?.Invoke(this, Config);
            }
        }

        private static void OnItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FenceControl fence)
            {
                fence.ItemsContainer.ItemsSource = e.NewValue as System.Collections.IEnumerable;
            }
        }
        
        private void RenameTab_Click(object sender, RoutedEventArgs e)
        {
            if (Config != null && Config.Tabs.Count > 0 && Config.ActiveTabIndex < Config.Tabs.Count)
            {
                var tab = Config.Tabs[Config.ActiveTabIndex];
                var dialog = new InputDialog("Rename Tab", "Enter new name:", tab.Name);
                if (dialog.ShowDialog() == true)
                {
                    tab.Name = dialog.ResultText;
                }
            }
        }

        private void UpdateVisuals()
        {
            if (Config == null) return;
            
            Canvas.SetLeft(this, Config.X);
            Canvas.SetTop(this, Config.Y);
            Width = Config.Width;
            Height = Config.Height;
        }

        #region Drag Move
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                CollapseButton_Click(sender, e);
                return;
            }

            _isDragging = true;
            _dragStart = e.GetPosition(Parent as UIElement);
            CaptureMouse();
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_isDragging && Parent is Canvas canvas)
            {
                var current = e.GetPosition(canvas);
                var deltaX = current.X - _dragStart.X;
                var deltaY = current.Y - _dragStart.Y;

                var newX = Canvas.GetLeft(this) + deltaX;
                var newY = Canvas.GetTop(this) + deltaY;

                newX = Math.Max(0, Math.Min(newX, canvas.ActualWidth - ActualWidth));
                newY = Math.Max(0, Math.Min(newY, canvas.ActualHeight - ActualHeight));

                Canvas.SetLeft(this, newX);
                Canvas.SetTop(this, newY);

                if (Config != null)
                {
                    Config.X = newX;
                    Config.Y = newY;
                }

                _dragStart = current;
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                ReleaseMouseCapture();
                ConfigChanged?.Invoke(this, Config);
            }
            base.OnMouseLeftButtonUp(e);
        }
        #endregion

        #region Multi-Edge Resize
        private void LeftResize_DragDelta(object sender, DragDeltaEventArgs e)
        {
            var newWidth = Math.Max(MinWidth, Width - e.HorizontalChange);
            if (newWidth != Width)
            {
                var delta = Width - newWidth;
                Width = newWidth;
                Canvas.SetLeft(this, Canvas.GetLeft(this) + delta);
                UpdateConfigSize();
            }
        }

        private void RightResize_DragDelta(object sender, DragDeltaEventArgs e)
        {
            Width = Math.Max(MinWidth, Width + e.HorizontalChange);
            UpdateConfigSize();
        }

        private void TopResize_DragDelta(object sender, DragDeltaEventArgs e)
        {
            var newHeight = Math.Max(MinHeight, Height - e.VerticalChange);
            if (newHeight != Height)
            {
                var delta = Height - newHeight;
                Height = newHeight;
                Canvas.SetTop(this, Canvas.GetTop(this) + delta);
                UpdateConfigSize();
            }
        }

        private void BottomResize_DragDelta(object sender, DragDeltaEventArgs e)
        {
            Height = Math.Max(MinHeight, Height + e.VerticalChange);
            UpdateConfigSize();
        }

        private void TopLeftResize_DragDelta(object sender, DragDeltaEventArgs e)
        {
            LeftResize_DragDelta(sender, e);
            TopResize_DragDelta(sender, e);
        }

        private void TopRightResize_DragDelta(object sender, DragDeltaEventArgs e)
        {
            RightResize_DragDelta(sender, e);
            TopResize_DragDelta(sender, e);
        }

        private void BottomLeftResize_DragDelta(object sender, DragDeltaEventArgs e)
        {
            LeftResize_DragDelta(sender, e);
            BottomResize_DragDelta(sender, e);
        }

        private void ResizeGrip_DragDelta(object sender, DragDeltaEventArgs e)
        {
            Width = Math.Max(MinWidth, Width + e.HorizontalChange);
            Height = Math.Max(MinHeight, Height + e.VerticalChange);
            UpdateConfigSize();
        }

        private void UpdateConfigSize()
        {
            if (Config != null)
            {
                Config.X = Canvas.GetLeft(this);
                Config.Y = Canvas.GetTop(this);
                Config.Width = Width;
                Config.Height = Height;
                ConfigChanged?.Invoke(this, Config);
            }
        }
        #endregion

        #region Collapse
        private void CollapseButton_Click(object sender, RoutedEventArgs e)
        {
            if (Config != null)
            {
                Config.IsCollapsed = !Config.IsCollapsed;
                var grid = (Grid)MainBorder.Child;
                var contentRow = grid.RowDefinitions[1]; // Content row is now index 1
                contentRow.Height = Config.IsCollapsed ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
                CollapseButton.Content = Config.IsCollapsed ? "▼" : "▲";
            }
        }
        #endregion

        #region Drag-Drop Items
        private void Item_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is DesktopItem item)
            {
                if (e.ClickCount == 2)
                {
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = item.FilePath,
                            UseShellExecute = true
                        });
                    }
                    catch { }
                }
                else
                {
                    _draggedItem = item;
                }
            }
        }

        private void Item_MouseMove(object sender, MouseEventArgs e)
        {
            if (_draggedItem != null && e.LeftButton == MouseButtonState.Pressed)
            {
                var data = new DataObject();
                data.SetData(typeof(DesktopItem), _draggedItem);
                // Include source fence ID and tab index for proper move operation
                data.SetData("SourceFenceId", Config?.Id ?? "");
                data.SetData("SourceTabIndex", Config?.ActiveTabIndex ?? 0);
                DragDrop.DoDragDrop(this, data, DragDropEffects.Move);
                _draggedItem = null;
            }
        }

        private void FenceControl_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(DesktopItem)))
            {
                e.Effects = DragDropEffects.Move;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void FenceControl_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(DesktopItem)))
            {
                var item = e.Data.GetData(typeof(DesktopItem)) as DesktopItem;
                if (item != null)
                {
                    // Extract source info for move operation
                    string sourceFenceId = e.Data.GetDataPresent("SourceFenceId") 
                        ? (string)e.Data.GetData("SourceFenceId") 
                        : "";
                    int sourceTabIndex = e.Data.GetDataPresent("SourceTabIndex") 
                        ? (int)e.Data.GetData("SourceTabIndex") 
                        : 0;
                    
                    ItemDropped?.Invoke(this, new ItemDropEventArgs(item, sourceFenceId, sourceTabIndex));
                }
            }
        }

        private void TabItem_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(DesktopItem)))
            {
                e.Effects = DragDropEffects.Move;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void TabItem_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(DesktopItem)))
            {
                var item = e.Data.GetData(typeof(DesktopItem)) as DesktopItem;
                if (item != null && sender is System.Windows.Controls.ListBoxItem listBoxItem)
                {
                    // Get the target tab index
                    int targetTabIndex = TabsList.ItemContainerGenerator.IndexFromContainer(listBoxItem);
                    if (targetTabIndex < 0) return;

                    // Extract source info
                    string sourceFenceId = e.Data.GetDataPresent("SourceFenceId") 
                        ? (string)e.Data.GetData("SourceFenceId") 
                        : "";
                    int sourceTabIndex = e.Data.GetDataPresent("SourceTabIndex") 
                        ? (int)e.Data.GetData("SourceTabIndex") 
                        : 0;
                    
                    ItemDroppedOnTab?.Invoke(this, new TabDropEventArgs(item, sourceFenceId, sourceTabIndex, targetTabIndex));
                }
            }
            e.Handled = true;
        }
        #endregion

        #region Context Menu Actions
        private void AddTab_Click(object sender, RoutedEventArgs e)
        {
            if (Config != null)
            {
                if (Config.IsPortal)
                {
                    // Portal Hub: Select a folder for the new tab
                    using var dialog = new System.Windows.Forms.FolderBrowserDialog();
                    if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        var tabName = System.IO.Path.GetFileName(dialog.SelectedPath);
                        if (string.IsNullOrEmpty(tabName)) tabName = dialog.SelectedPath; // Root drive
                        
                        Config.Tabs.Add(new FenceTab 
                        { 
                            Name = tabName,
                            PortalPath = dialog.SelectedPath
                        });
                        ConfigChanged?.Invoke(this, Config);
                    }
                }
                else
                {
                    // Standard Hub: Prompt for tab name
                    var inputDialog = new InputDialog("Add Tab", "Enter tab name:", $"Tab {Config.Tabs.Count + 1}");
                    if (inputDialog.ShowDialog() == true)
                    {
                        Config.Tabs.Add(new FenceTab { Name = inputDialog.ResultText });
                        ConfigChanged?.Invoke(this, Config);
                    }
                }
            }
        }

        public event EventHandler<BoxConfig>? FenceDeleted;

        private void DeleteFence_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ConfirmationDialog("Delete Hub", $"Are you sure you want to delete '{Config?.Title}'?");
            dialog.Owner = Window.GetWindow(this);
            
            if (dialog.ShowDialog() == true && Parent is Canvas canvas)
            {
                // Party Animation: Spin and Shrink!
                var duration = TimeSpan.FromMilliseconds(500);
                
                var transformGroup = new TransformGroup();
                var scaleTransform = new ScaleTransform(1, 1);
                var rotateTransform = new RotateTransform(0);
                transformGroup.Children.Add(scaleTransform);
                transformGroup.Children.Add(rotateTransform);
                
                this.RenderTransformOrigin = new Point(0.5, 0.5);
                this.RenderTransform = transformGroup;

                // Ease out (back) for a "pop" effect before shrinking
                var scaleAnimation = new System.Windows.Media.Animation.DoubleAnimation(0, duration) 
                { 
                    EasingFunction = new System.Windows.Media.Animation.BackEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseIn, Amplitude = 0.5 } 
                };
                
                // Spin 720 degrees
                var rotateAnimation = new System.Windows.Media.Animation.DoubleAnimation(0, 720, duration)
                {
                    EasingFunction = new System.Windows.Media.Animation.PowerEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseIn, Power = 3 }
                };

                var opacityAnimation = new System.Windows.Media.Animation.DoubleAnimation(0, duration);

                scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
                scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
                rotateTransform.BeginAnimation(RotateTransform.AngleProperty, rotateAnimation);
                this.BeginAnimation(OpacityProperty, opacityAnimation);

                var timer = new System.Windows.Threading.DispatcherTimer { Interval = duration };
                timer.Tick += (s, args) =>
                {
                    timer.Stop();
                    canvas.Children.Remove(this);
                    
                    // Notify parent to remove from config
                    if (Config != null)
                    {
                        FenceDeleted?.Invoke(this, Config);
                    }
                };
                timer.Start();
            }
        }
        
        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is DesktopItem item)
            {
                var dialog = new ConfirmationDialog("Delete File", $"Are you sure you want to delete '{item.Name}'?\nThis will move the file to the Recycle Bin.");
                dialog.Owner = Window.GetWindow(this);
                
                if (dialog.ShowDialog() == true)
                {
                    try
                    {
                        Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(
                            item.FilePath,
                            Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs, 
                            Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
                            
                        ItemDeleted?.Invoke(this, item);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Could not delete file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        #endregion
    }
}
