using System;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.Savers;
using _Project.Scripts.ScriptableObjects;
using _Project.Scripts.Session;
using Zenject;


namespace _Project.Scripts.Builds.Towers
{
    public class TowerBuilderFactory
    {
        private readonly MainGrowthCalculator _growth;
        private readonly GunFactory _gunFactory;
        private readonly SaveDataLevels _levelData;
        private readonly Wallet _wallet;
        private readonly FiringSwitch _firingSwitch;
        private readonly DiContainer _diContainer;
        private readonly BuildConfig _buildConfig;


        public TowerBuilderFactory(DiContainer diContainer, Saver saver, MainGrowthCalculator growth,
            GunFactory gunFactory, Wallet wallet, FiringSwitch firingSwitch, BuildConfig buildConfig)
        {
            _buildConfig = buildConfig;
            _diContainer = diContainer;
            _firingSwitch = firingSwitch;
            _wallet = wallet;
            _gunFactory = gunFactory;
            _growth = growth;
            _levelData = saver.LoadDataLevels();
        }

        public TowerBuilder CreateTowerBuilder(TowerType towerType)
        {
            int cost = towerType switch
            {
                TowerType.FastTower => _buildConfig.FastTowerCost,
                TowerType.StrongTower => _buildConfig.StrongTowerCost,
                _ => throw new ArgumentOutOfRangeException()
            };
            
            float damageMultiplayer =
                _growth.GetMultiply(MetaUpgradeType.TowerDamage, _levelData.GetLevel(MetaUpgradeType.TowerDamage));
            float speedMultiplayer =
                _growth.GetMultiply(MetaUpgradeType.TowerSpeed, _levelData.GetLevel(MetaUpgradeType.TowerSpeed));

            return new TowerBuilder(_diContainer.ResolveId<Tower>(towerType),
                _diContainer.ResolveId<TowerConfig>(towerType), _wallet, cost,
                _gunFactory.CreateGun, _firingSwitch, damageMultiplayer, speedMultiplayer);
        }
    }
}