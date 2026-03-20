using System;
using System.Windows;

namespace Bindings.Localization
{
    public static class LocalizationDictionaryManager
    {
        private static ResourceDictionary? currentDictionary;
        public static event EventHandler? LanguageChanged;

        public static void SetLanguage(string cultureName)
        {
            var language = cultureName.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "ru";
            var dictionary = new ResourceDictionary
            {
                Source = new Uri($"Resources/Strings.{language}.xaml", UriKind.Relative)
            };

            if (currentDictionary != null)
            {
                Application.Current.Resources.MergedDictionaries.Remove(currentDictionary);
            }

            Application.Current.Resources.MergedDictionaries.Add(dictionary);
            currentDictionary = dictionary;
            LanguageChanged?.Invoke(null, EventArgs.Empty);
        }

        public static string GetString(string key)
        {
            return Application.Current.Resources[key] as string ?? $"!{key}!";
        }
    }
}
