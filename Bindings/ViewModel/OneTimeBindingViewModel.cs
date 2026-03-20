using System.Windows;
using Bindings.Localization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bindings.ViewModel
{
    public partial class OneTimeBindingViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string oneTimeText = string.Empty;

        public OneTimeBindingViewModel()
        {
            ApplyLocalization();
            LocalizationDictionaryManager.LanguageChanged += (_, _) => ApplyLocalization();
        }

        [RelayCommand]
        private void Update()
        {
            OneTimeText = LocalizationDictionaryManager.GetString("OneTime_UpdatedText");
            MessageBox.Show(
                LocalizationDictionaryManager.GetString("OneTime_UpdateMessage"),
                LocalizationDictionaryManager.GetString("OneTime_UpdateMessageTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void ApplyLocalization()
        {
            OneTimeText = LocalizationDictionaryManager.GetString("OneTime_DefaultText");
        }
    }
}
