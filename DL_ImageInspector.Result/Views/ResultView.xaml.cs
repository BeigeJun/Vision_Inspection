using DL_ImageInspector.Core.Models;
using DL_ImageInspector.Result.ViewModels;
using System.Windows;

namespace DL_ImageInspector.Result.Views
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