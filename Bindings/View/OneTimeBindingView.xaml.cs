using System.Windows.Controls;
using Bindings.Localization;
using CodingSeb.Localization;

namespace Bindings.View
{
    public partial class OneTimeBindingView : UserControl
    {
        public OneTimeBindingView()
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
            txtSourceOneTime.Text = Loc.Tr("OneTime_ElementSourceValue");
        }
    }
}
