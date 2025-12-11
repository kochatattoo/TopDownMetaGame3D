using CodeBase.Infrastructure.Assetmanagement;
using CodeBase.Infrastructure.Services;
using CodeBase.Infrastructure.Services.Ads;
using CodeBase.Infrastructure.Services.IAP;
using CodeBase.Infrastructure.Services.PersistentProgress;
using CodeBase.Infrastructure.Services.SaveLoad;
using CodeBase.Infrastructure.Services.StaticData;
using CodeBase.Services.Input;
using CodeBase.UI.Services;
using UnityEngine;
using Zenject;

namespace CodeBase.Infrastructure.DI
{
    public class BootstrapInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<IStaticDataService>().To<StaticDataService>().AsSingle().NonLazy();
            Container.Bind<IAdsService>().To<AdsService>().AsSingle().NonLazy();
            Container.Bind<IGameStateMachine>().To<GameStateMachine>().AsSingle().NonLazy();
            Container.Bind<IAssets>().To<AssetProvider>().AsSingle().NonLazy();
            BindInputService();
            Container.Bind<IRandomService>().To<UnityRandomService>().AsSingle().NonLazy();
            Container.Bind<IPersistentProgressService>().To<PersistentProgressService>().AsSingle().NonLazy();
            Container.Bind<IIAPService>().To<IAPService>().AsSingle().NonLazy();
            Container.Bind<IUIFactory>().To<UIFactory>().AsSingle().NonLazy();
            Container.Bind<IWindowService>().To<WindowService>().AsSingle().NonLazy();
            Container.Bind<IGameFactory>().To<GameFactory>().AsSingle().NonLazy();
            Container.Bind<ISaveLoadService>().To<SaveLoadService>().AsSingle().NonLazy();
            Container.Bind<IReloadService>().To<ReloadService>().AsSingle().NonLazy();
        }

        private void BindInputService()
        {
            Container
              .Bind<IInputService>()
              .FromInstance(InputService())
              .AsSingle()
              .NonLazy();
        }

        private static IInputService InputService()
        {
            if (Application.isEditor)
                return new StandaloneInputService();
            else
            {
                return new MobileInputService();
            }
        }
    }
}
