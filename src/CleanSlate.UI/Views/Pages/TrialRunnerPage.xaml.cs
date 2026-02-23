using System.Windows.Controls;

namespace CleanSlate.UI.Views.Pages
{
    public partial class TrialRunnerPage : Page
    {
        public TrialRunnerPage()
        {
            InitializeComponent();
            LastSync.Text = $"Last sync: {System.DateTime.Now:G}";
        }
    }
}