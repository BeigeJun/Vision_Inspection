using DL_ImageInspector_Example.Models;
using DL_ImageInspector_Example.Services;
using DL_ImageInspector_Example.Views;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;

namespace DL_ImageInspector_Example.ViewModels
{
    public class MainViewModel : BindableBase
    {
        private readonly IInferenceService _inferenceService;

        // =====================
        // 바인딩 프로퍼티
        // =====================

        private string _currentImagePath;
        public string CurrentImagePath
        {
            get => _currentImagePath;
            set => SetProperty(ref _currentImagePath, value);
        }

        private ImageResult _currentResult;
        public ImageResult CurrentResult
        {
            get => _currentResult;
            set => SetProperty(ref _currentResult, value);
        }

        public ObservableCollection<ImageResult> Results { get; } = new ObservableCollection<ImageResult>();

        private ImageResult _selectedResult;
        public ImageResult SelectedResult
        {
            get => _selectedResult;
            set
            {
                SetProperty(ref _selectedResult, value);
                if (value != null)
                    CurrentImagePath = value.ImagePath;
            }
        }

        private string _folderPath;
        public string FolderPath
        {
            get => _folderPath;
            set => SetProperty(ref _folderPath, value);
        }

        private string _modelPath;
        public string ModelPath
        {
            get => _modelPath;
            set => SetProperty(ref _modelPath, value);
        }

        private bool _isModelLoaded;
        public bool IsModelLoaded
        {
            get => _isModelLoaded;
            set => SetProperty(ref _isModelLoaded, value);
        }

        private string _statusMessage = "폴더를 선택해주세요.";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string _selectedDevice = "CPU";
        public string SelectedDevice
        {
            get => _selectedDevice;
            set => SetProperty(ref _selectedDevice, value);
        }

        private string _selectedFormat = "ONNX";
        public string SelectedFormat
        {
            get => _selectedFormat;
            set => SetProperty(ref _selectedFormat, value);
        }

        private string[] _imagePaths = new string[0];
        private int _currentIndex = 0;

        // =====================
        // 커맨드
        // =====================
        public DelegateCommand LoadModelCommand { get; }
        public DelegateCommand SelectFolderCommand { get; }
        public DelegateCommand StartInspectionCommand { get; }
        public DelegateCommand NextImageCommand { get; }
        public DelegateCommand ShowAllResultsCommand { get; }

        // =====================
        // 생성자
        // =====================
        public MainViewModel(IInferenceService inferenceService)
        {
            _inferenceService = inferenceService;

            LoadModelCommand = new DelegateCommand(OnLoadModel);
            SelectFolderCommand = new DelegateCommand(OnSelectFolder);
            StartInspectionCommand = new DelegateCommand(async () => await OnStartInspection(), () => !IsBusy);
            NextImageCommand = new DelegateCommand(OnNextImage, () => !IsBusy);
            ShowAllResultsCommand = new DelegateCommand(OnShowAllResults);
        }

        // 모델 로드
        private void OnLoadModel()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "모델 파일 선택",
                Filter = "모델 파일|*.onnx;*.xml;*.trt|모든 파일|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                ModelPath = dialog.FileName;

                var realService = _inferenceService as InferenceService;
                if (realService == null) return;

                var backend = SelectedFormat switch
                {
                    "ONNX" => BackendType.ONNX,
                    "OpenVINO" => BackendType.OpenVINO,
                    "TensorRT" => BackendType.TensorRT,
                    _ => BackendType.ONNX
                };

                // 파일 경로가 아닌 폴더 경로만 넘겨야 함!
                string folderPath = System.IO.Path.GetDirectoryName(dialog.FileName);

                bool ok = realService.LoadModel(folderPath, SelectedDevice, backend, 900, 900);
                IsModelLoaded = ok;
                StatusMessage = ok ? "모델 로드 성공!" : "모델 로드 실패!";
            }
        }

        // 폴더 선택
        private void OnSelectFolder()
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog
            {
                Title = "이미지 폴더 선택"
            };

            if (dialog.ShowDialog() == true)
            {
                FolderPath = dialog.FolderName;
                _imagePaths = System.Linq.Enumerable.ToArray(
                    _inferenceService.GetImagePaths(FolderPath));
                _currentIndex = 0;
                Results.Clear();

                if (_imagePaths.Length > 0)
                {
                    CurrentImagePath = _imagePaths[0];
                    StatusMessage = $"이미지 {_imagePaths.Length}개 로드됨";
                }
                else
                {
                    StatusMessage = "이미지가 없습니다.";
                }
            }
        }

        // 검사 시작
        private async Task OnStartInspection()
        {
            if (_imagePaths.Length == 0) return;

            IsBusy = true;
            StartInspectionCommand.RaiseCanExecuteChanged();
            NextImageCommand.RaiseCanExecuteChanged();
            Results.Clear();

            await Task.Run(() =>
            {
                foreach (var path in _imagePaths)
                {
                    var result = _inferenceService.RunInference(path);
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Results.Add(result);
                        CurrentImagePath = path;
                        CurrentResult = result;
                        StatusMessage = $"검사 중... {Results.Count}/{_imagePaths.Length}";
                    });
                }
            });

            StatusMessage = $"검사 완료! 총 {Results.Count}개";
            IsBusy = false;
            StartInspectionCommand.RaiseCanExecuteChanged();
            NextImageCommand.RaiseCanExecuteChanged();
        }

        // 다음 이미지
        private void OnNextImage()
        {
            if (_imagePaths.Length == 0) return;
            _currentIndex = (_currentIndex + 1) % _imagePaths.Length;
            CurrentImagePath = _imagePaths[_currentIndex];
        }

        // 전체 결과 보기
        private void OnShowAllResults()
        {
            var vm = new ResultViewModel();
            var view = new ResultView(vm);
            vm.SetWindow(view);
            vm.LoadResults(Results);
            view.ShowDialog();
        }
    }
}