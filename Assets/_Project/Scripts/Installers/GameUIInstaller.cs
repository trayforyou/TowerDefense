using _Project.Scripts.Analytics;
using _Project.Scripts.AssetLoader.AddressablesLoader;
using _Project.Scripts.Builds.Towers;
using _Project.Scripts.Session;
using _Project.Scripts.UI;
using _Project.Scripts.UI.Presenters;
using _Project.Scripts.UI.Views;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Installers
{
    public class GameUIInstaller : MonoInstaller
    {
        [SerializeField] private Transform _canvasTransform;
        [SerializeField] private SessionView _sessionViewPrefab;
        
        public override void InstallBindings()
        {
            Container.Bind(typeof(AsyncViewContainer<>)).AsTransient().WithArguments(_canvasTransform);
            Container.Bind<SessionView>().FromComponentInNewPrefab(_sessionViewPrefab).UnderTransform(_canvasTransform).AsSingle();
            Container.BindInterfacesAndSelfTo<BuildMenuPresenter>()
                .FromMethod(context => new BuildMenuPresenter(
                    context.Container.Resolve<Wallet>(),
                    context.Container.Resolve<BuildValidator>(),
                    context.Container.Resolve<AsyncViewContainer<BuildInteractableMenuView>>(),
                    context.Container.ResolveId<TowerBuilder>(TowerType.StrongTower),
                    context.Container.ResolveId<TowerBuilder>(TowerType.FastTower),
                    context.Container.Resolve<AddressableKeysContainer>(),
                    context.Container.Resolve<GameInfoCollector>()))
                .AsSingle();
            Container.BindInterfacesAndSelfTo<ContinueOfferPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<SessionPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<CastleUpgradePresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<EndMenuPresenter>().AsSingle();
        }
    }
}