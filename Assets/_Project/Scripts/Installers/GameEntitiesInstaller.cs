using _Project.Scripts.AssetLoader;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.Builds.Towers;
using _Project.Scripts.Enemies;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Installers
{
    public class GameEntitiesInstaller : MonoInstaller
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private LayerMask _groundLayer;
        [SerializeField] private LayerMask _castleLayer;
        
        public override void InstallBindings()
        {
            Container.Bind<Camera>().FromInstance(_camera).AsSingle();
            Container.Bind<CastlePlacer>().AsTransient();
            Container.Bind<Enemy>().FromResolveGetter<BattleAssetsStorage>(storage => storage.EnemyPrefab).AsSingle();
            Container.Bind<Bullet>().FromResolveGetter<BattleAssetsStorage>(storage => storage.BulletPrefab).AsSingle();
            Container.Bind<Tower>().WithId(TowerType.StrongTower)
                .FromResolveGetter<BattleAssetsStorage>(storage => storage.StrongTowerPrefab).AsCached();
            Container.Bind<Tower>().WithId(TowerType.FastTower)
                .FromResolveGetter<BattleAssetsStorage>(storage => storage.FastTowerPrefab).AsCached();
            Container.Bind<LayerMask>().WithId(LayerType.GroundLayer).FromInstance(_groundLayer).AsCached();
            Container.Bind<LayerMask>().WithId(LayerType.CastleLayer).FromInstance(_castleLayer).AsCached();
            Container.Bind<Castle>()
                .FromMethod(context =>
                {
                    CastlePlacer placer = context.Container.Resolve<CastlePlacer>();
                    Camera camera = context.Container.Resolve<Camera>();
                    BattleAssetsStorage storage = context.Container.Resolve<BattleAssetsStorage>();
                    Castle castle = placer.PlaceAtScreenCenter(storage.CastlePrefab, camera, _groundLayer);
                    
                    context.Container.InjectGameObject(castle.gameObject);
                    
                    return castle;
                })
                .AsSingle();
        }
    }
}