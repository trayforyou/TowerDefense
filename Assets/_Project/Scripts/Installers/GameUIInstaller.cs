using _Project.Scripts.Builds;
using _Project.Scripts.Session;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Installers
{
    public class GameUIInstaller : MonoInstaller
    {
        [SerializeField] private Transform _canvasTransform;
        [SerializeField] private BuildMenu _buildMenuPrefab;
        [SerializeField] private UpgradeMenu _upgradeMenuPrefab;
        [SerializeField] private EndMenuViewer _endMenuPrefab;
        [SerializeField] private SessionViewer _sessionViewerPrefab;

        public override void InstallBindings()
        {
            Container.Bind<BuildMenu>().FromComponentInNewPrefab(_buildMenuPrefab).UnderTransform(_canvasTransform)
                .AsSingle();
            Container.Bind<UpgradeMenu>().FromComponentInNewPrefab(_upgradeMenuPrefab).UnderTransform(_canvasTransform)
                .AsSingle();
            Container.Bind<SessionViewer>().FromComponentInNewPrefab(_sessionViewerPrefab)
                .UnderTransform(_canvasTransform).AsSingle();
            Container.Bind<EndMenuViewer>().FromComponentInNewPrefab(_endMenuPrefab).UnderTransform(_canvasTransform)
                .AsSingle();
        }
    }
}