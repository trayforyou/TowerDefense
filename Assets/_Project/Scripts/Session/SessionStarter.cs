using _Project.Scripts.Builds;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.Savers;
using _Project.Scripts.ScriptableObjects;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Session
{
    public class SessionStarter : MonoBehaviour
    {
        private BuildMenu _buildMenu;
        private BuildConfig _buildConfig;
        private Castle _castle;
        private CastleConfig _castleConfig;
        private Saver _saver;
        private MainGrowthCalculator _growthCalculator;
        private SessionHandler _sessionHandler;
        private SaveDataLevels _levelData;
        private GunFactory _gunFactory;

        [Inject]
        public void Construct(
            BuildMenu buildMenu, BuildConfig buildConfig, Castle castle, CastleConfig castleConfig, Saver saver,
            MainGrowthCalculator growthCalculator, SessionHandler sessionHandler, GunFactory gunFactory)
        {
            _gunFactory = gunFactory;
            _buildMenu = buildMenu;
            _buildConfig = buildConfig;
            _castle = castle;
            _castleConfig = castleConfig;
            _saver = saver;
            _growthCalculator = growthCalculator;
            _sessionHandler = sessionHandler;
        }

        private void Awake()
        {
            _levelData = _saver.LoadDataLevels();
            _buildMenu.SetCostTowers(_buildConfig.FastTowerCost, _buildConfig.StrongTowerCost);
        }

        private void Start()
        {
            Gun tempGun = _gunFactory.CreateGun(new GunParameters(_castleConfig.StartDamageCastle,
                _castleConfig.StartDelayShootCastle, _castleConfig.RadiusRangeCastle, _castle.transform.position,
                _growthCalculator.GetMultiply(MetaUpgradeType.CastleDamage,
                    _levelData.GetLevel(MetaUpgradeType.CastleDamage)),
                _growthCalculator.GetMultiply(MetaUpgradeType.CastleSpeed,
                    _levelData.GetLevel(MetaUpgradeType.CastleSpeed))));

            _castle.SetConfig(_castleConfig, tempGun,
                _growthCalculator.GetMultiply(MetaUpgradeType.CastleHealth,
                    _levelData.GetLevel(MetaUpgradeType.CastleHealth)));
            _sessionHandler.Start();
        }
    }
}