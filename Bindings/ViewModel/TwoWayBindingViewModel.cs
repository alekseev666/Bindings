using Bindings.Localization;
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
            LocalizationManager.Instance.CultureChanged += (_, _) => ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            TwoWayText = LocalizationManager.Instance["TwoWay_DefaultText"];
        }
    }
}
