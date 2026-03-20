using System.ComponentModel;

namespace Bindings.Localization
{
    public sealed class LocalizationState : INotifyPropertyChanged
    {
        private static readonly LocalizationState InstanceValue = new();
        private string currentLanguage = "ru";

        public static LocalizationState Instance => InstanceValue;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string CurrentLanguage
        {
            get => currentLanguage;
            set
            {
                if (currentLanguage == value)
                {
                    return;
                }

                currentLanguage = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentLanguage)));
            }
        }
    }
}
