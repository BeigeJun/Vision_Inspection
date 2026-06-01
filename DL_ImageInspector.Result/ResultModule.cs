using DL_ImageInspector.Result.Views;
using Prism.Ioc;
using Prism.Modularity;

namespace DL_ImageInspector.Result
{
    public class ResultModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<ResultView>();
        }
    }
}