using System;
using Bindings.Localization;
using CodingSeb.Localization;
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
            OneWayText = string.Format(Loc.Tr("OneWay_UpdatedTextFormat"), DateTime.Now);
        }

        private void ApplyLocalization()
        {
            OneWayText = Loc.Tr("OneWay_DefaultText");
        }
    }
}
