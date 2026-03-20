using Bindings.Localization;
using CodingSeb.Localization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Bindings.ViewModel
{
    public partial class TwoWayBindingViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string twoWayText = string.Empty;

        public TwoWayBindingViewModel()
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

        private void ApplyLocalization()
        {
            TwoWayText = Loc.Tr("TwoWay_DefaultText");
        }
    }
}
