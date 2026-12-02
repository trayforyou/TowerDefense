using _Project.Scripts.Analytics;
using _Project.Scripts.Analytics.Firebase;
using _Project.Scripts.Builds;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.Builds.Towers;
using _Project.Scripts.Enemies;
using _Project.Scripts.ScriptableObjects;
using _Project.Scripts.Session;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Installers
{
    public class GameLogicInstaller : MonoInstaller
    {
        [SerializeField] private string _menuSceneName = "Menu";

        public override void InstallBindings()
        {
            Container.Bind<Wallet>().AsSingle();
            Container.Bind<FiringSwitch>().AsSingle();
            Container.Bind<GunFactory>().AsSingle();
            Container.Bind<TowerBuilderFactory>().AsSingle();
            Container.Bind<IGameInfoDispatcher>().To<FirebaseGameInfoDispatcher>().AsSingle();
            Container.Bind<BuildValidator>().AsSingle();
            Container.BindInterfacesAndSelfTo<EnemySpawner>().AsSingle();
            Container.BindInterfacesAndSelfTo<SpawnerCurator>().AsSingle();
            Container.BindInterfacesAndSelfTo<MoneyCollector>().AsSingle();
            Container.BindInterfacesAndSelfTo<InputDispatcher>().AsSingle();
            Container.BindInterfacesAndSelfTo<CastleUpHandler>().AsSingle();
            Container.BindInterfacesAndSelfTo<SessionHandler>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameInfoCollector>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SceneChanger>().AsSingle().WithArguments(_menuSceneName);

            Container.Bind<TowerBuilder>()
                .WithId(TowerType.StrongTower)
                .FromResolveGetter<TowerBuilderFactory>(factory => factory.CreateTowerBuilder(TowerType.StrongTower))
                .AsCached();
            Container.Bind<TowerBuilder>().WithId(TowerType.FastTower)
                .FromResolveGetter<TowerBuilderFactory>(factory => factory.CreateTowerBuilder(TowerType.FastTower))
                .AsCached();
            Container.BindInterfacesAndSelfTo<BuildHandler>()
                .FromMethod(context => new BuildHandler(
                    context.Container.Resolve<Wallet>(),
                    context.Container.Resolve<BuildValidator>(),
                    context.Container.Resolve<BuildMenu>(),
                    context.Container.ResolveId<TowerBuilder>(TowerType.StrongTower),
                    context.Container.ResolveId<TowerBuilder>(TowerType.FastTower)))
                .AsSingle();
            Container.Bind<CastleUpper>().FromMethod(context =>
            {
                UpgradeMenu upgradeMenu = context.Container.Resolve<UpgradeMenu>();
                return new CastleUpper(
                    context.Container.Resolve<CastleConfig>(),
                    context.Container.Resolve<Wallet>(),
                    context.Container.Resolve<Castle>(),
                    cost => upgradeMenu.ChangeCostUpgradeHealth(cost),
                    cost => upgradeMenu.ChangeCostUpgradeForce(cost),
                    cost => upgradeMenu.ChangeCostUpgradeSpeed(cost));
            }).AsSingle();
            Container.BindInterfacesAndSelfTo<InteractHandler>().FromMethod(context => new InteractHandler(
                    context.Container.ResolveId<LayerMask>(LayerType.GroundLayer),
                    context.Container.ResolveId<LayerMask>(LayerType.CastleLayer),
                    context.Container.Resolve<CastleUpHandler>(),
                    context.Container.Resolve<BuildHandler>(),
                    context.Container.Resolve<Camera>(),
                    context.Container.Resolve<InputDispatcher>()
                ))
                .AsSingle().NonLazy();
        }
    }
}