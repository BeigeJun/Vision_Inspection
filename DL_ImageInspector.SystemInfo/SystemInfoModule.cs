using DL_ImageInspector.SystemInfo.Services;
using DL_ImageInspector.SystemInfo.Views;
using DL_ImageInspector.SystemInfo.ViewModels;
using Prism.Ioc;
using Prism.Modularity;

namespace DL_ImageInspector.SystemInfo
{
    public class SystemInfoModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<ISystemInfoService, SystemInfoService>();
            containerRegistry.Register<SystemInfoViewModel>();
            containerRegistry.Register<SystemInfoView>();
        }
    }
}