using System.Windows.Controls;
using Bindings.Localization;
using CodingSeb.Localization;

namespace Bindings.View
{
    public partial class DefaultBindingView : UserControl
    {
        public DefaultBindingView()
        {
            InitializeComponent();
            UpdateLocalizedSources();
            LocalizationState.Instance.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(LocalizationState.CurrentLanguage))
                {
                    UpdateLocalizedSources();
                }
            };
        }

        private void UpdateLocalizedSources()
        {
            txtSourceDefault.Text = Loc.Tr("DefaultBinding_ElementSourceValue");
        }
    }
}
