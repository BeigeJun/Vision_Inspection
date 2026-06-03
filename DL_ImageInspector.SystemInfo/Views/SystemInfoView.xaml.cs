using DL_ImageInspector.SystemInfo.ViewModels;
using System.Windows;

namespace DL_ImageInspector.SystemInfo.Views
{
    public partial class SystemInfoView : Window
    {
        public SystemInfoView(SystemInfoViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.SetWindow(this);
        }
    }
}