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
            LocalizationManager.Instance.CultureChanged += (_, _) => ApplyLocalization();
        }

        [RelayCommand]
        private void Update()
        {
            OneWayText = string.Format(LocalizationManager.Instance["OneWay_UpdatedTextFormat"], DateTime.Now);
        }

        private void ApplyLocalization()
        {
            OneWayText = LocalizationManager.Instance["OneWay_DefaultText"];
        }
    }
}
