using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bindings.ViewModel
{
    public partial class OneWayBindingViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string oneWayText = "Только из ViewModel в View";

        [RelayCommand]
        private void Update()
        {
            OneWayText = $"Обновлено {System.DateTime.Now:HH:mm:ss}";
        }
    }
}
