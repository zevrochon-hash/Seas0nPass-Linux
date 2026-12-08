using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Seas0nPass.Views
{
    public partial class TetherView : UserControl
    {
        public TetherView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}