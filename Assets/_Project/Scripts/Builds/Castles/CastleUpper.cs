using System;
using _Project.Scripts.ScriptableObjects;
using _Project.Scripts.Session;

namespace _Project.Scripts.Builds.Castles
{
    public class CastleUpper
    {
        private readonly Upgrade _healthUpgrade;
        private readonly Upgrade _forceUpgrade;
        private readonly Upgrade _speedUpgrade;
        private readonly Wallet _wallet;
        private readonly CastleConfig _castleConfig;
        private readonly Castle _castle;
        
        private float _currentDelay;
        private int _currentDamage;

        public event Action OnUpgradeComplete;
        public event Action<int> HealthCostChanged;
        public event Action<int>  ForceCostChanged;
        public event Action<int> SpeedCostChanged;

        public int UpgradeCastleCost => _castleConfig.UpgradeCastleCost;

        public CastleUpper(CastleConfig castleConfig, Wallet wallet, Castle castle)
        {
            _wallet = wallet;
            _castleConfig = castleConfig;
            _currentDelay = castleConfig.StartDelayShootCastle;
            _currentDamage = castleConfig.StartDamageCastle;
            _castle = castle;
            
            _healthUpgrade = new Upgrade(castleConfig.UpgradeCastleCost, castleConfig.MaxCastleLevel,
                castleConfig.CostMultiplier, castle.UpHealth, OnHealthCostChanged);

            _forceUpgrade = new Upgrade(castleConfig.UpgradeCastleCost, castleConfig.MaxCastleLevel,
                castleConfig.CostMultiplier, UpgradeForce, OnForceCostChanged);

            _speedUpgrade = new Upgrade(castleConfig.UpgradeCastleCost, castleConfig.MaxCastleLevel,
                castleConfig.CostMultiplier, UpgradeSpeed, OnSpeedCostChanged);
        }
        
        public int GetHealthUpgradeCost() =>
            _healthUpgrade.CurrentCost;

        public int GetForceUpgradeCost() =>
            _forceUpgrade.CurrentCost;

        public int GetSpeedUpgradeCost() =>
            _speedUpgrade.CurrentCost;

        public void UpCastleHealth() =>
            ProcessUpgrade(_healthUpgrade);

        public void UpCastleForce() =>
            ProcessUpgrade(_forceUpgrade);

        public void UpCastleSpeed() =>
            ProcessUpgrade(_speedUpgrade);

        private void OnHealthCostChanged(int cost) =>
            HealthCostChanged?.Invoke(cost);

        private void OnForceCostChanged(int cost) =>
            ForceCostChanged?.Invoke(cost);

        private void OnSpeedCostChanged(int cost) =>
            SpeedCostChanged?.Invoke(cost);
        
        private void ProcessUpgrade(Upgrade upgrade)
        {
            upgrade.TryUpgrade(_wallet);
            OnUpgradeComplete?.Invoke();
        }
        
        private void UpgradeForce()
        {
            int tempDamage = _currentDamage;
            _currentDamage = (int)(_currentDamage * _castleConfig.UpgradeMultiplier);

            if (tempDamage == _currentDamage)
                _currentDamage++;

            _castle.UpForce(_currentDamage);
        }

        private void UpgradeSpeed()
        {
            _currentDelay /= _castleConfig.UpgradeMultiplier;
            _castle.UpSpeed(_currentDelay);
        }
    }
}