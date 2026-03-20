using Bindings.Localization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Bindings.ViewModel
{
    public partial class DefaultBindingViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string defaultText = string.Empty;

        public DefaultBindingViewModel()
        {
            ApplyLocalization();
            LocalizationDictionaryManager.LanguageChanged += (_, _) => ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            DefaultText = LocalizationDictionaryManager.GetString("DefaultBinding_DefaultText");
        }
    }
}
