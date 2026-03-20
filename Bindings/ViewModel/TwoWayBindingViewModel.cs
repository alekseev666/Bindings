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
            LocalizationDictionaryManager.LanguageChanged += (_, _) => ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            TwoWayText = LocalizationDictionaryManager.GetString("TwoWay_DefaultText");
        }
    }
}
