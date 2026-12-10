using _Project.Scripts.Analytics.Firebase;
using _Project.Scripts.AssetLoader;
using _Project.Scripts.AssetLoader.AddressablesLoader;
using _Project.Scripts.Savers;
using _Project.Scripts.ScriptableObjects;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Installers
{
    public class ProjectInstaller : MonoInstaller
    {
        [SerializeField] private LevelConfig _levelConfig;
        [SerializeField] private MoneyConfig _moneyConfig;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<BattleAssetsStorage>().AsSingle();
            Container.Bind<IAssetLoader>().To<AddressablesAssetLoader>().AsSingle();
            Container.Bind<AddressableKeysContainer>().AsSingle();
            Container.Bind<FirebaseCreator>().AsSingle();
            Container.Bind<Saver>().AsSingle();
            Container.Bind<MetaMoneyBank>().AsSingle();
            Container.Bind<MetaLevelController>().AsSingle();
            Container.Bind<LevelConfig>().FromInstance(_levelConfig).AsSingle();
            Container.Bind<MoneyConfig>().FromInstance(_moneyConfig).AsSingle();
            Container.Bind<MainGrowthCalculator>().AsSingle();
        }
    }
}