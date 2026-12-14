using _Project.Scripts.Ads;
using _Project.Scripts.Ads.UnityAds;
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
        [SerializeField] private AdsConfig _adsConfig;

        public override void InstallBindings()
        {
            Container.Bind<SessionCounter>().AsSingle();
            Container.Bind<MoneyConfig>().FromInstance(_moneyConfig).AsSingle();
            Container.Bind<LevelConfig>().FromInstance(_levelConfig).AsSingle();
            Container.Bind<AdsConfig>().FromInstance(_adsConfig).AsSingle();
            Container.Bind<IAdsService>().To<UnityAdsService>().AsSingle();
            Container.Bind<IAssetLoader>().To<AddressablesAssetLoader>().AsSingle();
            Container.BindInterfacesAndSelfTo<BattleAssetsStorage>().AsSingle();
            Container.Bind<AddressableKeysContainer>().AsSingle();
            Container.Bind<FirebaseCreator>().AsSingle();
            Container.Bind<Saver>().AsSingle();
            Container.Bind<MetaMoneyBank>().AsSingle();
            Container.Bind<MetaLevelController>().AsSingle();
            Container.Bind<MainGrowthCalculator>().AsSingle();
        }
    }
}