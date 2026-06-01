using DL_ImageInspector.Main.Views;
using Prism.Ioc;
using Prism.Modularity;

namespace DL_ImageInspector.Main
{
    public class MainModule : IModule
    {
        //모든 모듈 등록후 초기화 시점에서 호출
        public void OnInitialized(IContainerProvider containerProvider)
        {
        }

        //DI 컨테이너에 MainView 등록
        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<MainView>();
        }
    }
}