using _Project.Scripts.Builds;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Session;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Installers
{
    public class GameUIInstaller : MonoInstaller
    {
        [SerializeField] private BuildMenu _buildMenuPrefab; // TO DO перенести на assetLoader
        
        [SerializeField] private Transform _canvasTransform;
        [SerializeField] private SessionViewer _sessionViewerPrefab;

        public override void InstallBindings()
        {
            Container.Bind<SessionViewer>().FromComponentInNewPrefab(_sessionViewerPrefab)
                .UnderTransform(_canvasTransform).AsSingle();
            
            Container.Bind<BuildMenu>().FromComponentInNewPrefab(_buildMenuPrefab).UnderTransform(_canvasTransform)
                .AsSingle();
            Container.BindInterfacesAndSelfTo<CastleUpgradePresenter>().AsSingle().WithArguments(_canvasTransform);
            Container.BindInterfacesAndSelfTo<EndMenuPresenter>().AsSingle().WithArguments(_canvasTransform);
        }
    }
}