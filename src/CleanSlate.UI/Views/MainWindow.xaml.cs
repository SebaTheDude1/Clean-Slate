using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using CleanSlate.UI.Views.Pages;
using CleanSlate.Core.Interfaces;
using CleanSlate.UI.ViewModels;
using Microsoft.Extensions.Logging;

namespace CleanSlate.UI.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainWindowViewModel? _viewModel;
        private ILogger<MainWindow>? _logger;
        
        // DependencyProperty to expose collapsed state to XAML for bindings
        public static readonly DependencyProperty IsSidebarCollapsedProperty =
            DependencyProperty.Register(nameof(IsSidebarCollapsed), typeof(bool), typeof(MainWindow), new PropertyMetadata(false));

        public bool IsSidebarCollapsed
        {
            get => (bool)GetValue(IsSidebarCollapsedProperty);
            set => SetValue(IsSidebarCollapsedProperty, value);
        }
        

        private static void WriteLog(string message)
        {
            try
            {
                var path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "cleanslate_startup.log");
                System.IO.File.AppendAllText(path, DateTime.Now.ToString("o") + " " + message + Environment.NewLine);
            }
            catch { }
        }

        public MainWindow()
        {
            try
            {
                _logger = new LoggerFactory().CreateLogger<MainWindow>();
                _logger.LogInformation("Initializing MainWindow...");
                
                InitializeComponent();
                
                _viewModel = (MainWindowViewModel)DataContext;
                if (_viewModel == null)
                {
                    _logger?.LogWarning("DataContext is null, creating new MainWindowViewModel with fallback services");
                    try
                    {
                        // Use lightweight fallback implementations so the UI can start for debugging
                        var cleanSlateFallback = new Services.DummyCleanSlateService();
                        var aiFallback = new Services.DummyLocalAIService();
                        _viewModel = new MainWindowViewModel(cleanSlateFallback, aiFallback);
                        DataContext = _viewModel;
                    }
                    catch (Exception ex)
                    {
                        _logger?.LogError(ex, "Failed to create MainWindowViewModel without dependencies");
                        throw;
                    }
                }
                else
                {
                    _logger?.LogInformation("MainWindowViewModel obtained from container");
                }
                
                _logger?.LogInformation("MainWindow initialized successfully");
                // Hook onboarding close
                try
                {
                    CloseOnboardingButton.Click += CloseOnboardingButton_Click;


                    // Wire persistent collapse button
                    if (SidebarCollapseButton != null)
                    {
                        SidebarCollapseButton.Click += SidebarCollapseButton_Click;
                        // Ensure glyph reflects current state
                        SidebarCollapseGlyph.Text = IsSidebarCollapsed ? "\uE76C" : "\uE76B";
                    }

                    // Select first item by default
                    SidebarList.SelectedIndex = 0;

                    // If a frame already exists, navigate to initial selection
                    SidebarList_SelectionChanged(SidebarList, null);

                    // Show overlay on first run (use a simple flag file in Documents)
                    var flagPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "cleanslate_onboarded.flag");
                    if (!System.IO.File.Exists(flagPath))
                    {
                        OnboardingOverlay.Visibility = Visibility.Visible;
                    }
                }
                catch { }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "MainWindow initialization failed");
                
                // Log the exception
                System.Diagnostics.Debug.WriteLine($"MainWindow initialization failed: {ex.Message}");
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
                WriteLog("MainWindow initialization failed: " + ex.ToString());
                
                // Show error message to user
                var details = $"Failed to initialize application window: {ex.Message}\n\nDetails:\n{ex.ToString()}";
                MessageBox.Show(details, "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                
                // Close the application
                Application.Current.Shutdown(1);
            }
        }

        private void CloseOnboardingButton_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                OnboardingOverlay.Visibility = Visibility.Collapsed;
                var flagPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "cleanslate_onboarded.flag");
                System.IO.File.WriteAllText(flagPath, DateTime.Now.ToString("o"));
            }
            catch { }
        }

        private void CollapseSidebar(bool collapsed)
        {
            try
            {
                if (SidebarHost == null) return;

                double to = collapsed ? 68d : 280d;
                var anim = new DoubleAnimation
                {
                    To = to,
                    Duration = new Duration(TimeSpan.FromMilliseconds(320)),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
                };
                SidebarHost.BeginAnimation(FrameworkElement.WidthProperty, anim);
            }
            catch { }
        }

        private void SidebarCollapseButton_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                IsSidebarCollapsed = !IsSidebarCollapsed;
                CollapseSidebar(IsSidebarCollapsed);
                if (SidebarCollapseGlyph != null)
                {
                    SidebarCollapseGlyph.Text = IsSidebarCollapsed ? "\uE76C" : "\uE76B";
                }
            }
            catch { }
        }

        

        private void SidebarList_SelectionChanged(object sender, SelectionChangedEventArgs? e)
        {
            try
            {
                    if (SidebarList?.SelectedItem is System.Windows.Controls.ListBoxItem li && li.Tag is string tag)
                {
                    // Update header title
                    if (li.Content is StackPanel sp && sp.Children.Count >= 2 && sp.Children[1] is TextBlock tb)
                    {
                        PageTitle.Text = tb.Text.Trim();
                    }

                    PageTitle.Text ??= "Dashboard";

                    PageTopLastSyncUpdate();

                    Page page = CreatePageFromTag(tag);
                    if (page != null)
                    {
                        MainFrame.Navigate(page);

                        // animate content in: slide from right + fade
                        if (page.Content is FrameworkElement fe)
                        {
                            fe.RenderTransform = new TranslateTransform(20, 0);
                            fe.Opacity = 0;
                            var sb = new Storyboard();
                            var animX = new DoubleAnimation(20, 0, new Duration(TimeSpan.FromMilliseconds(320))) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
                            Storyboard.SetTarget(animX, fe);
                            Storyboard.SetTargetProperty(animX, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));
                            var animO = new DoubleAnimation(0, 1, new Duration(TimeSpan.FromMilliseconds(320)));
                            Storyboard.SetTarget(animO, fe);
                            Storyboard.SetTargetProperty(animO, new PropertyPath("Opacity"));
                            sb.Children.Add(animX);
                            sb.Children.Add(animO);
                            sb.Begin();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error during navigation selection change");
            }
        }

        private void PageTopLastSyncUpdate()
        {
            try
            {
                TopLastSync.Text = $"Last sync: {DateTime.Now:G}";
            }
            catch { }
        }

        private Page CreatePageFromTag(string tag)
        {
            return tag switch
            {
                "DashboardPage" => new DashboardPage(),
                "IdentityVaultPage" => new IdentityVaultPage(),
                "TrialRunnerPage" => new TrialRunnerPage(),
                "ForensicCleanupPage" => new ForensicCleanupPage(),
                "NetworkPivotPage" => new NetworkPivotPage(),
                "SettingsPage" => new SettingsPage(),
                _ => new DashboardPage(),
            };
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                // Confirm exit if system is morphed
                if (_viewModel?.CurrentState?.IsMorphed == true)
                {
                    var result = MessageBox.Show(
                        "The system is currently morphed. Are you sure you want to exit?",
                        "Confirm Exit",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.No)
                    {
                        e.Cancel = true;
                        return;
                    }
                }

                // Save application state
                _viewModel?.SaveApplicationState();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error during window closing");
            }
        }
    }
}
