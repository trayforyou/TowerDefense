using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace _Project.Scripts.AssetLoader.AddressablesLoader
{
    public class AddressablesAssetLoader : IAssetLoader
    {
        private readonly DiContainer _container;

        public AddressablesAssetLoader(DiContainer container) =>
            _container = container;

        public async UniTask<T> InstantiateAsync<T>(string key, Transform parent = null) where T : Component
        {
            GameObject instance = await Addressables.InstantiateAsync(key, parent).ToUniTask();
            _container.InjectGameObject(instance);

            if (instance.TryGetComponent(out T component))
                return component;

            ReleaseInstance(instance);
            throw new InvalidOperationException($"Unable to instantiate {typeof(T).Name} with key {key}");
        }
        
        public async UniTask<T> LoadAssetAsync<T>(string key) where T : Component
        {
            GameObject prefab = await Addressables.LoadAssetAsync<GameObject>(key).ToUniTask();
            
            if(prefab.TryGetComponent(out T component))
                return component;
            
            ReleaseAsset(prefab);
            throw new InvalidOperationException($"Unable to instantiate {typeof(T).Name} with key {key}");
        }

        public void ReleaseInstance(GameObject instance)
        {
            if (instance != null)
                Addressables.ReleaseInstance(instance);
        }

        public void ReleaseAsset(GameObject asset)
        {
            if(asset != null)
                Addressables.Release(asset);
        }
    }
}