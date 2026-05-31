using DL_ImageInspector_Example.ViewModels;
using System.Windows;

namespace DL_ImageInspector_Example.Views
{
    public partial class ResultView : Window
    {
        public ResultView(ResultViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}