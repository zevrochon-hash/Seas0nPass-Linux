using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Seas0nPass.Views
{
    public partial class StartView : UserControl
    {
        public StartView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}