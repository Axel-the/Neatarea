using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Input;
using LiteFences.Models;
using LiteFences.Services;

namespace LiteFences
{
    public partial class MainWindow : Window
    {
        private bool _isRolledUp = false;
        private double _expandedHeight;


        private FenceConfig _config;

        // Expose for App manager
        public FenceConfig Config 
        { 
            get => _config; 
            set 
            {
                 _config = value;
                 // If loaded, apply immediately
                 if(this.IsLoaded) ApplyConfig();
            }
        }

        private System.Windows.Threading.DispatcherTimer _collapseTimer;
        private bool _isDragging = false;
        private bool _isAnimating = false;

        public MainWindow()
        {
            InitializeComponent();
            
            // Mouse Events for Ghost Mode
            this.MouseEnter += OnMouseEnter;
            this.MouseLeave += OnMouseLeave;
            this.SizeChanged += Window_SizeChanged;
            
            // Timer for smooth collapse preventing flicker
            _collapseTimer = new System.Windows.Threading.DispatcherTimer();
            _collapseTimer.Interval = TimeSpan.FromMilliseconds(200);
            _collapseTimer.Tick += (s, e) => 
            {
                // Safety: If Left Button is pressed (Dragging file, Resizing window, Scrolling), DO NOT collapse.
                if (Mouse.LeftButton == MouseButtonState.Pressed)
                {
                    // Keep waiting until release
                    return; 
                }

                // Double check we are actually out and not dragging
                if (!this.IsMouseOver && !_isDragging)
                {
                    AnimateHeight(false);
                }
                _collapseTimer.Stop();
            };
            
            this.Loaded += MainWindow_Loaded;
            
            // Ensure transparent background logic
            this.Background = System.Windows.Media.Brushes.Transparent;
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            // If user is Manually Resizing (and not animating), save the new height
            if (!_isAnimating && this.Height > 60 && !_isRolledUp)
            {
                _config.ExpandedHeight = this.Height;
            }
        }

        private void OnMouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            _collapseTimer.Stop(); // Cancel any pending collapse
            
            // Only open if currently closed (rolled up)
            // Avoid re-triggering if already open or currently animating to open
            if (_isRolledUp && !_isAnimating)
            {
                AnimateHeight(true);
            }
        }

        private void OnMouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            // Don't start collapse timer if:
            // - Currently animating (the snap might cause false MouseLeave)
            // - Already collapsed
            // - Dragging
            if (_isAnimating || _isRolledUp || _isDragging)
            {
                return;
            }
            
            // Delay collapse to allow bridging gaps or quick movements
            _collapseTimer.Start();
        }
        


        public void UpdateLockState(bool isLocked)
        {
            this.ResizeMode = isLocked ? ResizeMode.NoResize : ResizeMode.CanResizeWithGrip;
        }

        // Called by App to get fresh data before save
        public void SyncConfigState()
        {
             if (_config == null) _config = new FenceConfig();
             
            _config.Left = this.Left;
            _config.Top = this.Top;
            _config.Width = this.Width;
            
            // Allow Update of Expanded Height only if we are currently expanded
            if(this.Height > 50)
            {
               _config.Height = this.Height;
               _config.ExpandedHeight = this.Height;
               _config.IsRolledUp = false;
            }
            else
            {
               // If rolled up, keep the old ExpandedHeight value
               // But ensure IsRolledUp is tracked if we used that explicitly
               _config.IsRolledUp = true; 
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Apply Desktop Pinning
            try
            {
               DesktopPinner.PinToDesktop(this);
            }
            catch {}
            
            // Check Config
            if(_config == null) _config = new FenceConfig();
             
             // Initial Load
             if(string.IsNullOrEmpty(_config.DirectoryPath)) 
                 _config.DirectoryPath = @"C:\Users\Public\Documents";

             ApplyConfig();
             LoadFiles(_config.DirectoryPath);
             
             // Initial Lock State check
             var app = System.Windows.Application.Current as App;
             if(app != null) UpdateLockState(app.AreFencesLocked);

        // Initial State: "Blinds Up" (Collapsed but visible bar)
             this.Opacity = 1.0; 
             this.HeaderBorder.Opacity = 1.0;

             // Ensure we have a valid expanded height remembered
             if(_config.ExpandedHeight < 50) _config.ExpandedHeight = 300; // Default if new
             
             // Start collapsed
             this.Height = 40;
             ApplyVisuals();
        }
        
        private void Customize_Click(object sender, RoutedEventArgs e)
        {
            SyncConfigState(); // Capture current position before editing
            
            // Capture current position EXACTLY as it is
            double currentTop = this.Top;
            double currentLeft = this.Left;
            var previousDirection = _config.Direction;
            
            var settings = new FenceSettingsWindow(_config);
            if (settings.ShowDialog() == true)
            {
                // Check if direction changed
                bool directionChanged = previousDirection != _config.Direction;
                
                ApplyConfig();
                ApplyVisuals();
                
                // If direction changed, restore the EXACT position
                if (directionChanged)
                {
                    this.Top = currentTop;
                    this.Left = currentLeft;
                    _config.Top = this.Top;
                    _config.Left = this.Left;
                }
                
                SaveState();
            }
        }
        
        private void ApplyVisuals()
        {
             // 1. Layout is ALWAYS the same: Header at Top (Row 0), Content below (Row 1)
             // The difference between Up/Down is only in the ANIMATION, not the layout
             if (MainGrid != null)
             {
                 var rows = MainGrid.RowDefinitions;
                 if (rows.Count >= 2)
                 {
                     // Standard layout: Header at Top, Content at Bottom
                     rows[0].Height = new GridLength(30);
                     rows[1].Height = new GridLength(1, GridUnitType.Star);

                     System.Windows.Controls.Grid.SetRow(HeaderBorder, 0); // Header top
                     System.Windows.Controls.Grid.SetRow(TintBorder, 1); // Content bottom

                     HeaderBorder.CornerRadius = new CornerRadius(8, 8, 0, 0);
                     TintBorder.CornerRadius = new CornerRadius(0, 0, 8, 8);
                 }
             }

             // 2. Tint Opacity
             try
             {
                 var brush = new System.Windows.Media.SolidColorBrush(
                     System.Windows.Media.Color.FromArgb(
                         (byte)(_config.BackgroundOpacity * 255), 0, 0, 0));
                 
                 if (TintBorder != null)
                 {
                     TintBorder.Background = brush;
                 }
             }
             catch{}

             // 3. Title Color
             try
             {
                 var color = System.Windows.Media.ColorConverter.ConvertFromString(_config.TitleColor);
                 if (color != null)
                     TitleText.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)color);
             }
             catch { }
             
             // 4. Show/Hide Title Logic
             if (!_config.ShowTitle && _isRolledUp)
                 TitleText.Visibility = Visibility.Hidden;
             else
                 TitleText.Visibility = Visibility.Visible;
        }

        private void CheckAutoDirection()
        {
            // Auto-detect best direction based on screen position
            // If the bottom of the fence is within 15% of the screen bottom, flip UP.
            var screenHeight = System.Windows.SystemParameters.PrimaryScreenHeight;
            var currentBottom = this.Top + this.Height;
            
            bool shouldBeUp = currentBottom > (screenHeight * 0.85);
            
            if (shouldBeUp && _config.Direction != ExpandDirection.Up)
            {
                _config.Direction = ExpandDirection.Up;
                ApplyVisuals();
            }
            else if (!shouldBeUp && _config.Direction != ExpandDirection.Up && _config.Direction == ExpandDirection.Up) 
            {
                // Optional: Auto-revert to Down if moved away?
                // The user only asked "change to put it in the taskbar".
                // Let's allow auto-switch back for convenience.
                 _config.Direction = ExpandDirection.Down;
                 ApplyVisuals();
            }
        }

        private void Header_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            CheckAutoDirection();
            SaveState();
        }
        
        private void AnimateHeight(bool open)
        {
            if (_config.Direction == ExpandDirection.Up)
            {
                AnimateUp(open);
            }
            else
            {
                AnimateDown(open);
            }
        }

        private void AnimateDown(bool open)
        {
            // Standard animation: Top stays fixed, Height changes, content grows DOWN
            double targetHeight = open 
                ? (_config.ExpandedHeight > 40 ? _config.ExpandedHeight : 300) 
                : 40;

            if (open) 
            {
                _isRolledUp = false;
                TitleText.Visibility = Visibility.Visible;
            }
            else 
            {
                _isRolledUp = true;
            }

            _isAnimating = true;
            
            this.BeginAnimation(Window.HeightProperty, null);

            var anim = new System.Windows.Media.Animation.DoubleAnimation(targetHeight, TimeSpan.FromMilliseconds(200));
            anim.EasingFunction = new System.Windows.Media.Animation.ExponentialEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut };
            anim.Completed += (s, e) => 
            { 
                _isAnimating = false; 
                this.Height = targetHeight;
                if(!open && !_config.ShowTitle) TitleText.Visibility = Visibility.Hidden;
            };
            
            this.BeginAnimation(Window.HeightProperty, anim);
        }

        private void AnimateUp(bool open)
        {
            // SNAP WINDOW, ANIMATE CONTENT technique
            // Layout: Header at TOP (Row 0), Content below (Row 1)
            // Animation: Window snaps upward, content animates to reveal/hide
            // Visual effect: Bar "jumps up" instantly, content "fills in" below it
            
            double targetWindowHeight = open 
                ? (_config.ExpandedHeight > 40 ? _config.ExpandedHeight : 300) 
                : 40;
            
            // Content height is window height minus header (30px)
            double targetContentHeight = (targetWindowHeight - 30) > 0 ? (targetWindowHeight - 30) : 0;

            // Calculate where the window should be to keep BOTTOM edge fixed
            double currentBottom = this.Top + this.ActualHeight;
            double targetTop = currentBottom - targetWindowHeight;

            // Stop any running animations
            this.BeginAnimation(Window.HeightProperty, null);
            this.BeginAnimation(Window.TopProperty, null);
            if (TintBorder != null)
            {
                TintBorder.BeginAnimation(System.Windows.Controls.Border.HeightProperty, null);
            }

            _isAnimating = true;

            if (open)
            {
                // OPENING: Snap window to full size UP, animate content growing DOWN
                _isRolledUp = false;
                TitleText.Visibility = Visibility.Visible;
                
                // Prepare content (starts at 0 height, aligned to TOP so it grows downward)
                if (TintBorder != null)
                {
                    TintBorder.VerticalAlignment = VerticalAlignment.Top;
                    TintBorder.Height = 0;
                }
                
                // Snap window to final position (content is 0 height so minimal visual change)
                this.Top = targetTop;
                this.Height = targetWindowHeight;
                
                // Animate content growing downward from the header
                if (TintBorder != null)
                {
                    var anim = new System.Windows.Media.Animation.DoubleAnimation(targetContentHeight, TimeSpan.FromMilliseconds(200));
                    anim.EasingFunction = new System.Windows.Media.Animation.ExponentialEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut };
                    anim.Completed += (s, e) => 
                    {
                        _isAnimating = false;
                        TintBorder.BeginAnimation(System.Windows.Controls.Border.HeightProperty, null);
                        TintBorder.Height = double.NaN; // Return to auto
                        TintBorder.VerticalAlignment = VerticalAlignment.Stretch;
                    };
                    TintBorder.BeginAnimation(System.Windows.Controls.Border.HeightProperty, anim);
                }
                else
                {
                    _isAnimating = false;
                }
            }
            else
            {
                // CLOSING: Animate content shrinking UP, then snap window down
                _isRolledUp = true;
                
                if (TintBorder != null)
                {
                    // Lock current height for animation (aligned to Top)
                    TintBorder.VerticalAlignment = VerticalAlignment.Top;
                    TintBorder.Height = TintBorder.ActualHeight;
                    
                    var anim = new System.Windows.Media.Animation.DoubleAnimation(0, TimeSpan.FromMilliseconds(200));
                    anim.EasingFunction = new System.Windows.Media.Animation.ExponentialEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut };
                    anim.Completed += (s, e) => 
                    {
                        // Content is now hidden, snap window to collapsed size
                        double finalBottom = this.Top + this.ActualHeight;
                        this.Height = 40;
                        this.Top = finalBottom - 40;
                        
                        if (!_config.ShowTitle) TitleText.Visibility = Visibility.Hidden;
                        
                        // Cleanup
                        _isAnimating = false;
                        TintBorder.BeginAnimation(System.Windows.Controls.Border.HeightProperty, null);
                        TintBorder.Height = double.NaN;
                        TintBorder.VerticalAlignment = VerticalAlignment.Stretch;
                    };
                    TintBorder.BeginAnimation(System.Windows.Controls.Border.HeightProperty, anim);
                }
                else
                {
                    this.Height = 40;
                    this.Top = currentBottom - 40;
                    _isAnimating = false;
                }
            }
        }

        private void LoadFiles(string path)
        {
            var files = new List<FileItem>();
            try
            {
                if (Directory.Exists(path))
                {
                    // Add ".." for parent if acceptable
                    // logic: if path is not root
                    
                    // Add Directories
                    foreach (var d in Directory.GetDirectories(path))
                    {
                        var info = new DirectoryInfo(d);
                        if ((info.Attributes & FileAttributes.Hidden) != 0) continue;

                        files.Add(new FileItem 
                        { 
                            Name = info.Name, 
                            FullPath = d,
                            IsFolder = true,
                            FileIcon = IconHelper.GetIcon(d, true) 
                        });
                    }

                    // Add Files
                    foreach (var f in Directory.GetFiles(path))
                    {
                        var info = new FileInfo(f);
                        if ((info.Attributes & FileAttributes.Hidden) != 0)
                            continue;

                        files.Add(new FileItem 
                        { 
                            Name = System.IO.Path.GetFileName(f), 
                            FullPath = f,
                            IsFolder = false,
                            FileIcon = IconHelper.GetIcon(f, true)
                        });
                    }
                }
            }
            catch { }
            
            FilesList.ItemsSource = files;
            // Update Title to show current folder name
            this.TitleText.Text = new DirectoryInfo(path).Name;
        }

        private void Window_Drop(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
            {
                string[] droppedFiles = (string[])e.Data.GetData(System.Windows.DataFormats.FileDrop);
                if (droppedFiles != null && !string.IsNullOrEmpty(_config.DirectoryPath))
                {
                    foreach (string file in droppedFiles)
                    {
                        try
                        {
                            string fileName = System.IO.Path.GetFileName(file);
                            string destPath = System.IO.Path.Combine(_config.DirectoryPath, fileName);
                            
                            // Don't move if it's already there
                            if (file.Equals(destPath, StringComparison.OrdinalIgnoreCase))
                                continue;

                            File.Move(file, destPath);
                        }
                        catch (Exception ex)
                        {
                            // Could show a little popup or ignore
                            System.Diagnostics.Debug.WriteLine(ex.Message);
                        }
                    }
                    // Refresh List
                    LoadFiles(_config.DirectoryPath);
                }
            }
        }

        private void Header_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Lock Check
            var app = System.Windows.Application.Current as App;
            if (app != null && app.AreFencesLocked) return;

            if (e.ClickCount == 2)
            {
                ToggleRollUp();
            }
            else
            {
                if (e.ChangedButton == MouseButton.Left)
                {
                    _isDragging = true;
                    try 
                    {
                         this.DragMove(); 
                    }
                    finally
                    {
                        // Ensure flag is reset even if DragMove blocks or throws
                        _isDragging = false; 
                    }
                }
            }
        }



        private void ToggleRollUp()
        {
            if (_isRolledUp)
            {
                this.Height = _expandedHeight;
                _isRolledUp = false;
            }
            else
            {
                _expandedHeight = this.ActualHeight;
                this.Height = 30; // Header Height
                _isRolledUp = true;
            }
            SaveState();
        }

        private void OpenFolder_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_config.DirectoryPath) && Directory.Exists(_config.DirectoryPath))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = _config.DirectoryPath,
                    UseShellExecute = true,
                    Verb = "open"
                });
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
             try
             {
                 var parent = Directory.GetParent(_config.DirectoryPath);
                 if (parent != null)
                 {
                     _config.DirectoryPath = parent.FullName;
                     LoadFiles(_config.DirectoryPath);
                 }
             }
             catch {}
        }

        private void ApplyConfig()
        {
            if (_config == null) return;

            this.Left = _config.Left;
            this.Top = _config.Top;
            this.Width = _config.Width;
            
            if (_config.IsRolledUp)
            {
                _expandedHeight = _config.ExpandedHeight > 0 ? _config.ExpandedHeight : 300;
                this.Height = 30; 
                _isRolledUp = true;
            }
            else
            {
                this.Height = _config.Height > 0 ? _config.Height : 300;
                _expandedHeight = this.Height;
                _isRolledUp = false;
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
             if(_config != null)
                LoadFiles(_config.DirectoryPath);
        }
        
        private void SaveState()
        {
           // Internal save triggers are removed in favor of Central SaveAll
           // But we can trigger app save if needed
           // (Application.Current as App).SaveAll();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            // Just close this individual fence logic
            // Remove from app list logic handled in Settings or manually here
            var app = System.Windows.Application.Current as App;
            if(app != null)
            {
                app.OpenFences.Remove(this);
            }
            this.Close();
        }

        private void File_Click(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                var item = (sender as FrameworkElement).DataContext as FileItem;
                if (item != null)
                {
                    if (item.IsFolder)
                    {
                        // Navigate
                        _config.DirectoryPath = item.FullPath;
                        LoadFiles(_config.DirectoryPath);
                        // No auto-save on nav required immediately
                    }
                    else
                    {
                        // Open File
                        try 
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                            {
                                FileName = item.FullPath,
                                UseShellExecute = true
                            });
                        }
                        catch {}
                    }
                }
            }
        }
    }
}
