using DL_ImageInspector_Example.Services;
using DL_ImageInspector_Example.Views;
using Prism.DryIoc;
using Prism.Ioc;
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
    }

}
