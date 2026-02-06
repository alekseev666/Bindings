namespace Bindings.ViewModel
{
    public class TriggersViewModel : BaseViewModel
    {
        private bool _isSpecial;
        public bool IsSpecial
        {
            get => _isSpecial;
            set => SetProperty(ref _isSpecial, value);
        }

        private string _inputText = "";
        public string InputText
        {
            get => _inputText;
            set => SetProperty(ref _inputText, value);
        }
    }
}
