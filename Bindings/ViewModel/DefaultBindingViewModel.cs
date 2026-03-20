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
            LocalizationManager.Instance.CultureChanged += (_, _) => ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            DefaultText = LocalizationManager.Instance["DefaultBinding_DefaultText"];
        }
    }
}
