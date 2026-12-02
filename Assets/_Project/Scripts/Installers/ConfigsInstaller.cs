using _Project.Scripts.ScriptableObjects;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Installers
{
    [CreateAssetMenu(fileName = "ConfigsInstaller", menuName = "Installers/ConfigsInstaller")]
    public class ConfigsInstaller : ScriptableObjectInstaller<ConfigsInstaller>
    {
        [SerializeField] private TowerConfig _strongTowerConfig;
        [SerializeField] private TowerConfig _fastTowerConfig;
        [SerializeField] private EnemiesConfig _enemiesConfig;
        [SerializeField] private ShooterConfig _shooterConfig;
        [SerializeField] private CastleConfig _castleConfig;
        [SerializeField] private BuildConfig _buildConfig;

        public override void InstallBindings()
        {
            Container.Bind<EnemiesConfig>().FromInstance(_enemiesConfig).AsSingle();
            Container.Bind<ShooterConfig>().FromInstance(_shooterConfig).AsSingle();
            Container.Bind<CastleConfig>().FromInstance(_castleConfig).AsSingle();
            Container.Bind<BuildConfig>().FromInstance(_buildConfig).AsSingle();
            Container.Bind<TowerConfig>().WithId(TowerType.FastTower).FromInstance(_fastTowerConfig).AsCached();
            Container.Bind<TowerConfig>().WithId(TowerType.StrongTower).FromInstance(_strongTowerConfig).AsCached();
        }
    }
}