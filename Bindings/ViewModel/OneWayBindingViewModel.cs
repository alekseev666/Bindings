using System.Windows.Input;

namespace Bindings.ViewModel
{
    public class OneWayBindingViewModel : BaseViewModel
    {
        private string _oneWayText = "Исходный текст";
        public string OneWayText
        {
            get => _oneWayText;
            set => SetProperty(ref _oneWayText, value);
        }

      
    }
}
