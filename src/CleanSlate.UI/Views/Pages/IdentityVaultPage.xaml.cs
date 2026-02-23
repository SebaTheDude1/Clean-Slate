using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CleanSlate.UI.Models;
using CleanSlate.UI.Services;

namespace CleanSlate.UI.Views.Pages
{
    public partial class IdentityVaultPage : Page
    {
        private readonly IdentityVaultService _vault;
        private readonly LaunchService _launcher;
        private readonly FormFillerService _filler;

        public IdentityVaultPage()
        {
            InitializeComponent();
            try
            {
                _vault = Prism.Ioc.ContainerLocator.Container.Resolve(typeof(CleanSlate.UI.Services.IdentityVaultService)) as CleanSlate.UI.Services.IdentityVaultService ?? new IdentityVaultService();
            }
            catch
            {
                _vault = new IdentityVaultService();
            }
            try
            {
                _launcher = Prism.Ioc.ContainerLocator.Container.Resolve(typeof(LaunchService)) as LaunchService ?? new LaunchService();
            }
            catch
            {
                _launcher = new LaunchService();
            }
            _filler = new FormFillerService(_launcher);

            GenerateButton.Click += GenerateButton_Click;
            Loaded += IdentityVaultPage_Loaded;
        }

        private void IdentityVaultPage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshList();
            // Populate proxies if a NetworkPivot service exists in container (best-effort)
            try
            {
                // Attempt to resolve a simple proxy list from NetworkPivot if present
                var net = Prism.Ioc.ContainerLocator.Container.Resolve(typeof(object));
            }
            catch { }
        }

        private void RefreshList()
        {
            var profiles = _vault.ListProfiles().ToList();
            ProfilesList.ItemsSource = profiles;

            // Wire up buttons
            foreach (var container in FindVisualChildren<Button>(this))
            {
                var content = container.Content?.ToString();
                if (content == "Assign VCC") container.Click += AssignVcc_Click;
                if (content == "Launch") container.Click += Launch_Click;
                if (content == "Delete") container.Click += Delete_Click;
                if (content == "Save Session") container.Click += SaveSession_Click;
                if (content == "Fill Form") container.Click += FillForm_Click;
            }
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            var p = PersonaGenerator.Generate();
            _vault.CreateProfile(p);
            RefreshList();
        }

        private void AssignVcc_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is string id)
            {
                MessageBox.Show($"Assign VCC is a stub. Profile: {id}", "Assign VCC", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void Launch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button b && b.Tag is string id)
                {
                    var profile = _vault.ListProfiles().FirstOrDefault(x => x.Id == id);
                    if (profile != null)
                    {
                        var proxy = (ProxyDropdown.SelectedItem as string);
                        await _launcher.LaunchProfileAsync(profile, proxy);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Launch Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is string id)
            {
                var res = MessageBox.Show("Delete this profile? This will remove stored data and cannot be undone.", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (res != MessageBoxResult.Yes) return;

                try
                {
                    await _launcher.CloseProfileAsync(id);
                }
                catch { }

                _vault.DeleteProfile(id);
                RefreshList();
            }
        }

        private async void SaveSession_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is string id)
            {
                try
                {
                    await _launcher.SaveProfileStateAsync(id);
                    MessageBox.Show("Session saved.", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void FillForm_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is string id)
            {
                var profile = _vault.ListProfiles().FirstOrDefault(x => x.Id == id);
                if (profile == null) return;

                var url = FormUrlText.Text ?? string.Empty;
                if (string.IsNullOrWhiteSpace(url))
                {
                    MessageBox.Show("Please enter a form URL in the top input.", "Missing URL", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Parse actions JSON from FormActionsText
                try
                {
                    var actions = System.Text.Json.JsonSerializer.Deserialize<System.Collections.Generic.List<CleanSlate.UI.Services.FormAction>>(FormActionsText.Text ?? "[]");
                    if (actions == null || actions.Count == 0)
                    {
                        MessageBox.Show("No form actions provided.", "No Actions", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var ok = await _filler.RunFormFillAsync(profile, url, actions);
                    MessageBox.Show(ok ? "Form filler completed." : "Form filler failed.", "Form Filler", MessageBoxButton.OK, ok ? MessageBoxImage.Information : MessageBoxImage.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Parse Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private static System.Collections.Generic.IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null) yield break;
            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(depObj, i);
                if (child is T t) yield return t;
                foreach (var childOfChild in FindVisualChildren<T>(child)) yield return childOfChild;
            }
        }
    }
}