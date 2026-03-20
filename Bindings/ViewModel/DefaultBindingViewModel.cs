using Bindings.Localization;
using CodingSeb.Localization;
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
            DefaultText = Loc.Tr("DefaultBinding_DefaultText");
        }
    }
}
