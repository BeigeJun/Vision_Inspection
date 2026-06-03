using DL_ImageInspector.Core.Models;
using DL_ImageInspector.Core.Services;
using DL_ImageInspector.Result.Views;
using DL_ImageInspector.Result.ViewModels;
using DL_ImageInspector.SystemInfo.Services;
using DL_ImageInspector.SystemInfo.ViewModels;
using DL_ImageInspector.SystemInfo.Views;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace DL_ImageInspector.Main.ViewModels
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

        private double _progressValue;
        public double ProgressValue
        {
            get => _progressValue;
            set => SetProperty(ref _progressValue, value);
        }

        private string _progressText = "0 / 0";
        public string ProgressText
        {
            get => _progressText;
            set => SetProperty(ref _progressText, value);
        }

        private double _confidenceValue;
        public double ConfidenceValue
        {
            get => _confidenceValue;
            set => SetProperty(ref _confidenceValue, value);
        }

        private double _cpuValue;
        public double CPUValue
        {
            get => _cpuValue;
            set => SetProperty(ref _cpuValue, value);
        }

        private string _cpuPercent = "0%";
        public string CPUPercent
        {
            get => _cpuPercent;
            set => SetProperty(ref _cpuPercent, value);
        }

        private double _gpuValue;
        public double GPUValue
        {
            get => _gpuValue;
            set => SetProperty(ref _gpuValue, value);
        }

        private string _gpuPercent = "0%";
        public string GPUPercent
        {
            get => _gpuPercent;
            set => SetProperty(ref _gpuPercent, value);
        }

        private string[] _imagePaths = new string[0];
        private int _currentIndex = 0;

        private DispatcherTimer _timer;
        private System.Diagnostics.PerformanceCounter _cpuCounter;
        private ulong _totalVramMiB;
        private bool _isGpuQuerying = false;

        // =====================
        // 커맨드
        // =====================
        public DelegateCommand LoadModelCommand { get; }
        public DelegateCommand SelectFolderCommand { get; }
        public DelegateCommand StartInspectionCommand { get; }
        public DelegateCommand NextImageCommand { get; }
        public DelegateCommand ShowAllResultsCommand { get; }
        public DelegateCommand ShowSystemInfoCommand { get; }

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
            ShowSystemInfoCommand = new DelegateCommand(OnShowSystemInfo);

            _cpuCounter = new System.Diagnostics.PerformanceCounter("Processor", "% Processor Time", "_Total");
            _cpuCounter.NextValue(); // 첫 호출은 항상 0 - 워밍업

            // nvidia-smi로 총 VRAM 읽기
            try
            {
                string output = RunNvidiaSmi("--query-gpu=memory.total --format=csv,noheader,nounits");
                if (ulong.TryParse(output.Trim(), out ulong totalMiB))
                    _totalVramMiB = totalMiB;
            }
            catch { }

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(1000);
            _timer.Tick += OnTimerTick;
            _timer.Start();
        }

        // 모델 로드
        private void OnLoadModel()
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog
            {
                Title = "폴더 선택"
            };

            if (dialog.ShowDialog() == true)
            {
                ModelPath = dialog.FolderName;

                var realService = _inferenceService as InferenceService;
                if (realService == null) return;

                var backend = SelectedFormat switch
                {
                    "ONNX" => BackendType.ONNX,
                    "OpenVINO" => BackendType.OpenVINO,
                    "TensorRT" => BackendType.TensorRT,
                    _ => BackendType.ONNX
                };

                bool ok = realService.LoadModel(ModelPath, SelectedDevice, backend, 900, 900);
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
                        ProgressValue = (double)Results.Count / _imagePaths.Length * 100;
                        ProgressText = $"{Results.Count} / {_imagePaths.Length}";
                        ConfidenceValue = result.Confidence * 100;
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

        // 시스템 정보 보기
        private void OnShowSystemInfo()
        {
            var service = new SystemInfoService();
            var vm = new SystemInfoViewModel(service);
            var view = new SystemInfoView(vm);
            view.ShowDialog();
        }

        // 타이머 틱
        private void OnTimerTick(object sender, EventArgs e)
        {
            // CPU 점유율
            try
            {
                float cpu = _cpuCounter.NextValue();
                CPUValue = cpu;
                CPUPercent = $"{cpu:F1}%";
            }
            catch
            {
                CPUPercent = "N/A";
            }

            // GPU VRAM - nvidia-smi (백그라운드, 중복 실행 방지)
            if (!_isGpuQuerying)
            {
                _isGpuQuerying = true;
                Task.Run(() =>
                {
                    try
                    {
                        string output = RunNvidiaSmi("--query-gpu=memory.used --format=csv,noheader,nounits");
                        if (ulong.TryParse(output.Trim(), out ulong usedMiB))
                        {
                            double vramPercent = _totalVramMiB > 0 ? (double)usedMiB / _totalVramMiB * 100.0 : 0;
                            float usedGB = usedMiB / 1024f;
                            float totalGB = _totalVramMiB / 1024f;
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                GPUValue = vramPercent;
                                GPUPercent = $"{usedGB:F1} / {totalGB:F1} GB ({vramPercent:F1}%)";
                            });
                        }
                    }
                    catch
                    {
                        Application.Current.Dispatcher.Invoke(() => GPUPercent = "N/A");
                    }
                    finally
                    {
                        _isGpuQuerying = false;
                    }
                });
            }
        }

        private static string RunNvidiaSmi(string args)
        {
            var psi = new ProcessStartInfo("nvidia-smi", args)
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            return proc?.StandardOutput.ReadToEnd() ?? "";
        }
    }
}