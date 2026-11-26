using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.Builds.Towers;
using _Project.Scripts.Enemies;
using UnityEngine;
using Zenject;

public enum TowerType
{
    FastTower,
    StrongTower
}

public enum LayerType
{
    GroundLayer,
    CastleLayer
}

public class GameEntitiesInstaller : MonoInstaller
{
    [SerializeField] private Camera _camera;
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private Castle _castlePrefab;
    [SerializeField] private Tower _fastTowerPrefab;
    [SerializeField] private Tower _strongTowerPrefab;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private LayerMask _castleLayer;

    
    public override void InstallBindings()
    {
        Container.Bind<Camera>()
            .FromInstance(_camera)
            .AsSingle();   
        Container.Bind<CastlePlacer>()
            .AsSingle();
        Container.Bind<Castle>()
            .FromMethod(context =>
                {
                    var placer = context.Container.Resolve<CastlePlacer>();
                    Camera camera =  context.Container.Resolve<Camera>();
                    return placer.PlaceAtScreenCenter(_castlePrefab, camera,_groundLayer);
                })
            .AsSingle();
        Container.Bind<Enemy>()
            .FromInstance(_enemyPrefab)
            .AsSingle();
        Container.Bind<Bullet>()
            .FromInstance(_bulletPrefab)
            .AsSingle();
        Container.Bind<Tower>()
            .WithId(TowerType.StrongTower)
            .FromInstance(_strongTowerPrefab)
            .AsCached();
        Container.Bind<Tower>()
            .WithId(TowerType.FastTower)
            .FromInstance(_fastTowerPrefab)
            .AsCached();
        Container.Bind<LayerMask>()
            .WithId(LayerType.GroundLayer)
            .FromInstance(_groundLayer)
            .AsCached();
        Container.Bind<LayerMask>()
            .WithId(LayerType.CastleLayer)
            .FromInstance(_castleLayer)
            .AsCached();

    }
}