using System.Windows.Controls;

namespace CleanSlate.UI.Views.Pages
{
    public partial class NetworkPivotPage : Page
    {
        public NetworkPivotPage()
        {
            InitializeComponent();
            LastSync.Text = $"Last sync: {System.DateTime.Now:G}";
        }
    }
}