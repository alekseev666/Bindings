using CommunityToolkit.Mvvm.ComponentModel;

namespace Bindings.ViewModel
{
    public partial class DefaultBindingViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string defaultText = "Картина";
    }
}
