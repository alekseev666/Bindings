using System.Windows.Controls;
using Bindings.Localization;
using CodingSeb.Localization;

namespace Bindings.View
{
    public partial class TwoWayBindingView : UserControl
    {
        public TwoWayBindingView()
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
            txtLeft.Text = Loc.Tr("TwoWay_ElementSourceValue");
        }
    }
}
