using System.Windows;
using System.Linq;
using LiteFences.Models;

namespace LiteFences
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            LoadFences();
        }

        private void LoadFences()
        {
            var app = System.Windows.Application.Current as App;
            if (app != null)
            {
                // Simple projection for display
                FencesList.ItemsSource = app.OpenFences.Select(f => f.Config).ToList();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as System.Windows.Controls.Button;
            var config = btn.Tag as FenceConfig;
            
            var app = System.Windows.Application.Current as App;
            if (app != null && config != null)
            {
                var targetWindow = app.OpenFences.FirstOrDefault(w => w.Config == config);
                if (targetWindow != null)
                {
                    targetWindow.Close();
                    app.OpenFences.Remove(targetWindow);
                }
                LoadFences(); // Refresh
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
