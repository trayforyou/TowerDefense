using _Project.Scripts.Analytics;
using _Project.Scripts.Analytics.Firebase;
using _Project.Scripts.AssetLoader;
using _Project.Scripts.AssetLoader.AddressablesLoader;
using _Project.Scripts.Builds.Towers;
using _Project.Scripts.MainMenuScene;
using _Project.Scripts.UI;
using _Project.Scripts.UI.Presenters;
using _Project.Scripts.UI.Views;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Installers
{
    public class MenuInstaller : MonoInstaller
    {
        [SerializeField] private MainMenuView mainMenuView;
        [SerializeField] private Transform _canvasTransform;
        [SerializeField] private GameStarter _gameStarter;

        public override void InstallBindings()
        {
            Container.Bind(typeof(AsyncViewContainer<>)).AsTransient().WithArguments(_canvasTransform);
            Container.Bind<IAssetLoader>().To<AddressablesAssetLoader>().AsSingle();
            Container.Bind<IMenuInfoDispatcher>().To<FirebaseMenuInfoDispatcher>().AsSingle();
            Container.BindInterfacesAndSelfTo<MainMenuPresenter>().AsSingle();
            Container.Bind<MainMenuView>().FromInstance(mainMenuView).AsSingle();
            Container.Bind<GameStarter>().FromInstance(_gameStarter).AsSingle();
            Container.BindInterfacesAndSelfTo<MenuInfoCollector>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<UpgradeHandler>().AsSingle().WithArguments(_canvasTransform).NonLazy();
        }
    }
}