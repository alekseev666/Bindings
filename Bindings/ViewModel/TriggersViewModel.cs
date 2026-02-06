using CommunityToolkit.Mvvm.ComponentModel;

namespace Bindings.ViewModel
{
    public partial class TriggersViewModel : BaseViewModel
    {
        [ObservableProperty]
        private bool isSpecial;

        [ObservableProperty]
        private string inputText = "";
    }
}
