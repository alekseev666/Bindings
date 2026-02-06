namespace Bindings.ViewModel
{
    public class TwoWayBindingViewModel : BaseViewModel
    {
        private string _twoWayText = "Москва";
        public string TwoWayText
        {
            get => _twoWayText;
            set => SetProperty(ref _twoWayText, value);
        }
    }
}
