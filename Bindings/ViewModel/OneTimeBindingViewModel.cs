using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bindings.ViewModel
{
    public partial class OneTimeBindingViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string oneTimeText = "Одноразовое значение";

        [RelayCommand]
        private void Update()
        {
            OneTimeText = "Обновлено";
        }
    }
}
