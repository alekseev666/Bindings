using System.Windows.Input;

namespace Bindings.ViewModel
{
    public class OneTimeBindingViewModel : BaseViewModel
    {
        private string _oneTimeText = "<Это основной текст который должен меняться>";
        public string OneTimeText
        {
            get => _oneTimeText;
            set => SetProperty(ref _oneTimeText, value);
        }

        public ICommand UpdateCommand { get; }

        public OneTimeBindingViewModel()
        {
            UpdateCommand = new RelayCommand(_ => TryUpdate());
        }

        public void TryUpdate()
        {
            _oneTimeText = "Новый текст";
            OnPropertyChanged(nameof(OneTimeText));
        }
    }
}
