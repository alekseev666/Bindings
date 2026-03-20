using System;
using Bindings.Localization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bindings.ViewModel
{
    public partial class OneWayBindingViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string oneWayText = string.Empty;

        public OneWayBindingViewModel()
        {
            ApplyLocalization();
            LocalizationDictionaryManager.LanguageChanged += (_, _) => ApplyLocalization();
        }

        [RelayCommand]
        private void Update()
        {
            OneWayText = string.Format(LocalizationDictionaryManager.GetString("OneWay_UpdatedTextFormat"), DateTime.Now);
        }

        private void ApplyLocalization()
        {
            OneWayText = LocalizationDictionaryManager.GetString("OneWay_DefaultText");
        }
    }
}
