using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Seas0nPass.Views
{
    public partial class PatchView : UserControl
    {
        public PatchView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}