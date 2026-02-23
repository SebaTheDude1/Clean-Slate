using System.Windows.Controls;

namespace CleanSlate.UI.Views.Pages
{
    public partial class ForensicCleanupPage : Page
    {
        public ForensicCleanupPage()
        {
            InitializeComponent();
            LastSync.Text = $"Last sync: {System.DateTime.Now:G}";
        }
    }
}