    using _Project.Scripts.Analytics;
    using _Project.Scripts.Analytics.Firebase;
    using _Project.Scripts.MainMenuScene;
    using UnityEngine;
    using Zenject;

    namespace _Project.Scripts.Installers
    {
        public class MenuInstaller : MonoInstaller
        {
            [SerializeField] private MainMenu _mainMenu;
            [SerializeField] private Transform _canvasTransform;
            [SerializeField] private MainUpgraderMenu _mainUpgraderMenuPrefab;
            [SerializeField] private GameStarter _gameStarter;

            public override void InstallBindings()
            {
                Container.Bind<IMenuInfoDispatcher>().To<FirebaseMenuInfoDispatcher>().AsSingle();
                Container.BindInterfacesAndSelfTo<MainMenuPresenter>().AsSingle();
                Container.Bind<MainMenu>().FromInstance(_mainMenu).AsSingle();
                Container.Bind<GameStarter>().FromInstance(_gameStarter).AsSingle();
                Container.BindInterfacesAndSelfTo<MenuInfoCollector>().AsSingle().NonLazy();
                Container.BindInterfacesAndSelfTo<UpgradeHandler>().AsSingle().NonLazy();
                Container.Bind<MainUpgraderMenu>().FromComponentInNewPrefab(_mainUpgraderMenuPrefab)
                    .UnderTransform(_canvasTransform).AsSingle();
            }
        }
    }