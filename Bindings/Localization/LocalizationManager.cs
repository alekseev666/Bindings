using System;
using System.ComponentModel;
using System.Globalization;
using System.Resources;

namespace Bindings.Localization
{
    public sealed class LocalizationManager : INotifyPropertyChanged
    {
        private static readonly Lazy<LocalizationManager> LazyInstance = new(() => new LocalizationManager());
        private readonly ResourceManager resourceManager;
        private CultureInfo culture;

        public static LocalizationManager Instance => LazyInstance.Value;

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler? CultureChanged;

        private LocalizationManager()
        {
            resourceManager = new ResourceManager("Bindings.Resources.Strings", typeof(LocalizationManager).Assembly);
            culture = CultureInfo.GetCultureInfo("ru-RU");
        }

        public CultureInfo Culture
        {
            get => culture;
            set
            {
                if (Equals(culture, value))
                {
                    return;
                }

                culture = value;
                CultureInfo.CurrentUICulture = value;
                CultureInfo.CurrentCulture = value;
                OnPropertyChanged(nameof(Culture));
                OnPropertyChanged("Item[]");
                CultureChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public string this[string key] => resourceManager.GetString(key, culture) ?? $"!{key}!";

        public void SetCulture(string cultureName)
        {
            Culture = CultureInfo.GetCultureInfo(cultureName);
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
