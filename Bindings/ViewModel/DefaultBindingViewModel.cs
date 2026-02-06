namespace Bindings.ViewModel
{
    public class DefaultBindingViewModel : BaseViewModel
    {
        private string _defaultText = "Картина";
        public string DefaultText
        {
            get => _defaultText;
            set => SetProperty(ref _defaultText, value);
        }
    }
}
