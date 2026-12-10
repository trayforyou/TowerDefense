using System;
using System.Threading;
using _Project.Scripts.AssetLoader.AddressablesLoader;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.Builds.Towers;
using _Project.Scripts.Enemies;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.AssetLoader
{
    public class BattleAssetsStorage : IDisposable
    {
        private readonly IAssetLoader _assetLoader;
        private readonly AddressableKeysContainer _keysContainer;
        private readonly CancellationTokenSource _tokenSource;

        public Castle CastlePrefab { get; private set; }
        public Enemy EnemyPrefab { get; private set; }
        public Tower FastTowerPrefab { get; private set; }
        public Tower StrongTowerPrefab { get; private set; }
        public Bullet BulletPrefab { get; private set; }

        public BattleAssetsStorage(IAssetLoader assetLoader, AddressableKeysContainer keysContainer)
        {
            _assetLoader = assetLoader;
            _keysContainer = keysContainer;
            _tokenSource = new CancellationTokenSource();
        }
        
        public void Dispose()
        {
            _tokenSource.Cancel();
            ReleaseAll();
        }

        public async UniTask PreloadAsync()
        {
            if (CastlePrefab != null)
                return;

            (CastlePrefab, EnemyPrefab, FastTowerPrefab, StrongTowerPrefab, BulletPrefab) = await UniTask.WhenAll(
                _assetLoader.LoadAssetAsync<Castle>(_keysContainer.Castle),
                _assetLoader.LoadAssetAsync<Enemy>(_keysContainer.Enemy),
                _assetLoader.LoadAssetAsync<Tower>(_keysContainer.FastTower),
                _assetLoader.LoadAssetAsync<Tower>(_keysContainer.StrongTower),
                _assetLoader.LoadAssetAsync<Bullet>(_keysContainer.Bullet)
            );
            
            if(_tokenSource.IsCancellationRequested)
                ReleaseAll();
        }

        public void ReleaseAll()
        {
            ReleaseComponent(CastlePrefab);
            ReleaseComponent(EnemyPrefab);
            ReleaseComponent(FastTowerPrefab);
            ReleaseComponent(StrongTowerPrefab);
            ReleaseComponent(BulletPrefab);

            CastlePrefab = null;
            EnemyPrefab = null;
            FastTowerPrefab = null;
            StrongTowerPrefab = null;
            BulletPrefab = null;
        }

        private void ReleaseComponent<T>(T prefab) where T : Component
        {
            if (prefab != null)
                _assetLoader.ReleaseAsset(prefab.gameObject);
        }
    }
}