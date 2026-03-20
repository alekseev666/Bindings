using System;
using System.Windows;
using System.Windows.Controls;
using Bindings.Localization;
using CodingSeb.Localization;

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
                Loc.Instance.CurrentLanguage = cultureName;
                LocalizationState.Instance.CurrentLanguage = cultureName;
            }
        }

        private void SetInitialLanguageSelection()
        {
            LanguageCombo.SelectedIndex = 0;
            Loc.Instance.CurrentLanguage = "ru";
            LocalizationState.Instance.CurrentLanguage = "ru";
        }
    }
}
