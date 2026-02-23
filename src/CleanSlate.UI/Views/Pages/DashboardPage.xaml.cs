using System.Windows.Controls;

namespace CleanSlate.UI.Views.Pages
{
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            LastSync.Text = $"Last sync: {System.DateTime.Now:G}";
        }
    }
}