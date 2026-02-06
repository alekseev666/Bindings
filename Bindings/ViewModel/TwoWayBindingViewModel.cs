using CommunityToolkit.Mvvm.ComponentModel;

namespace Bindings.ViewModel
{
    public partial class TwoWayBindingViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string twoWayText = "Измените меня!";
    }
}
