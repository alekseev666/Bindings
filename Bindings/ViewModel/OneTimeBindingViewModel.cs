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
            LocalizationManager.Instance.CultureChanged += (_, _) => ApplyLocalization();
        }

        [RelayCommand]
        private void Update()
        {
            OneTimeText = LocalizationManager.Instance["OneTime_UpdatedText"];
            MessageBox.Show(
                LocalizationManager.Instance["OneTime_UpdateMessage"],
                LocalizationManager.Instance["OneTime_UpdateMessageTitle"],
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void ApplyLocalization()
        {
            OneTimeText = LocalizationManager.Instance["OneTime_DefaultText"];
        }
    }
}
