using DL_ImageInspector.SystemInfo.Models;
using DL_ImageInspector.SystemInfo.Services;
using Prism.Commands;
using Prism.Mvvm;

namespace DL_ImageInspector.SystemInfo.ViewModels
{
    public class SystemInfoViewModel : BindableBase
    {
        private readonly ISystemInfoService _systemInfoService;

        private SystemInfoData _systemInfo;
        public SystemInfoData SystemInfo
        {
            get => _systemInfo;
            set => SetProperty(ref _systemInfo, value);
        }

        public string OnnxStatus => SystemInfo?.IsOnnxAvailable == true ? "✔ 사용 가능" : "✘ 사용 불가";
        public string OpenVinoStatus => SystemInfo?.IsOpenVinoAvailable == true ? "✔ 사용 가능" : "✘ 사용 불가";
        public string TensorRtStatus => SystemInfo?.IsTensorRtAvailable == true ? "✔ 사용 가능" : "✘ 사용 불가";

        public DelegateCommand CloseCommand { get; }
        private System.Windows.Window _window;

        public SystemInfoViewModel(ISystemInfoService systemInfoService)
        {
            _systemInfoService = systemInfoService;
            CloseCommand = new DelegateCommand(() => _window?.Close());
            LoadSystemInfo();
        }

        private void LoadSystemInfo()
        {
            SystemInfo = _systemInfoService.GetSystemInfo();
            RaisePropertyChanged(nameof(OnnxStatus));
            RaisePropertyChanged(nameof(OpenVinoStatus));
            RaisePropertyChanged(nameof(TensorRtStatus));
        }

        public void SetWindow(System.Windows.Window window)
        {
            _window = window;
        }
    }
}