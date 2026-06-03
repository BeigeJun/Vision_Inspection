using DL_ImageInspector.Core.Services;
using DL_ImageInspector.Main;
using DL_ImageInspector.Main.Views;
using DL_ImageInspector.Result;
using DL_ImageInspector.SystemInfo;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Modularity;
using System.Windows;

namespace DL_ImageInspector_Example
{
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainView>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<IInferenceService, InferenceService>();
        }

        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            moduleCatalog.AddModule<MainModule>();
            moduleCatalog.AddModule<ResultModule>();
            moduleCatalog.AddModule<SystemInfoModule>();
        }
    }
}