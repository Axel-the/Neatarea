using System;
using System.Windows;
using LiteFences.Models;

namespace LiteFences
{
    public partial class FenceSettingsWindow : Window
    {
        private FenceConfig _config;

        public FenceSettingsWindow(FenceConfig config)
        {
            InitializeComponent();
            _config = config;
            LoadValues();
        }

        private void LoadValues()
        {
            if (_config.Direction == ExpandDirection.Up)
                RadioUp.IsChecked = true;
            else
                RadioDown.IsChecked = true;

            OpacitySlider.Value = _config.BackgroundOpacity;
            ColorInput.Text = _config.TitleColor;
            CheckShowTitle.IsChecked = _config.ShowTitle;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Save back to config object
            _config.Direction = (RadioUp.IsChecked == true) ? ExpandDirection.Up : ExpandDirection.Down;
            _config.BackgroundOpacity = OpacitySlider.Value;
            _config.TitleColor = ColorInput.Text;
            _config.ShowTitle = CheckShowTitle.IsChecked == true;

            this.DialogResult = true;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
