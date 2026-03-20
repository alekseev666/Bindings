using System.Windows.Controls;
using Bindings.Localization;
using CodingSeb.Localization;

namespace Bindings.View
{
    public partial class OneWayBindingView : UserControl
    {
        public OneWayBindingView()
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
            txtSourceOneWay.Text = Loc.Tr("OneWay_ElementSourceValue");
        }
    }
}
