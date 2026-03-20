using System;
using System.Windows;
using System.Windows.Controls;
using Bindings.Localization;

namespace Bindings
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetInitialLanguageSelection();
        }

        private void OnLanguageChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LanguageCombo.SelectedItem is ComboBoxItem item && item.Tag is string cultureName)
            {
                LocalizationManager.Instance.SetCulture(cultureName);
            }
        }

        private void SetInitialLanguageSelection()
        {
            var cultureName = LocalizationManager.Instance.Culture.Name;
            LanguageCombo.SelectedIndex = cultureName.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        }
    }
}
