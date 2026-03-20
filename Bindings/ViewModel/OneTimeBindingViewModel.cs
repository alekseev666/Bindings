using System.Windows;
using Bindings.Localization;
using CodingSeb.Localization;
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
            LocalizationState.Instance.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(LocalizationState.CurrentLanguage))
                {
                    ApplyLocalization();
                }
            };
        }

        [RelayCommand]
        private void Update()
        {
            OneTimeText = Loc.Tr("OneTime_UpdatedText");
            MessageBox.Show(
                Loc.Tr("OneTime_UpdateMessage"),
                Loc.Tr("OneTime_UpdateMessageTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void ApplyLocalization()
        {
            OneTimeText = Loc.Tr("OneTime_DefaultText");
        }
    }
}
