using System;
using System.IO;
using System.Windows;
using Bindings.Localization;
using CodingSeb.Localization;
using CodingSeb.Localization.Loaders;

namespace Bindings
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            LocalizationLoader.Instance.FileLanguageLoaders.Add(new JsonFileLoader());
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Strings.loc.json");
            LocalizationLoader.Instance.AddFile(filePath);
            Loc.Instance.CurrentLanguage = "ru";
            LocalizationState.Instance.CurrentLanguage = "ru";
        }
    }
}
