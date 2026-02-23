using System.Windows.Controls;

namespace CleanSlate.UI.Views.Pages
{
    public partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
            LastSync.Text = $"Last sync: {System.DateTime.Now:G}";
        }
    }
}