using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Seas0nPass.Views
{
    public partial class DFUView : UserControl
    {
        public DFUView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}