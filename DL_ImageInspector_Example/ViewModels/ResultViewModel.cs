using DL_ImageInspector_Example.Models;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.Linq;

namespace DL_ImageInspector_Example.ViewModels
{
    public class ResultViewModel : BindableBase
    {
        public ObservableCollection<ImageResult> Results { get; } = new ObservableCollection<ImageResult>();

        private int _totalCount;
        public int TotalCount
        {
            get => _totalCount;
            set => SetProperty(ref _totalCount, value);
        }

        private int _okCount;
        public int OkCount
        {
            get => _okCount;
            set => SetProperty(ref _okCount, value);
        }

        private int _defectCount;
        public int DefectCount
        {
            get => _defectCount;
            set => SetProperty(ref _defectCount, value);
        }

        public DelegateCommand CloseCommand { get; }

        private System.Windows.Window _window;

        public ResultViewModel()
        {
            CloseCommand = new DelegateCommand(() => _window?.Close());
        }

        public void SetWindow(System.Windows.Window window)
        {
            _window = window;
        }

        public void LoadResults(ObservableCollection<ImageResult> results)
        {
            Results.Clear();
            foreach (var r in results)
                Results.Add(r);

            TotalCount = Results.Count;
            OkCount = Results.Count(r => !r.IsDefect);
            DefectCount = Results.Count(r => r.IsDefect);
        }
    }
}