using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace _Project.Scripts.AssetLoader.AddressablesLoader
{
    public class AddressablesAssetLoader : IAssetLoader
    {
        public async UniTask<T> InstantiateAsync<T>(string key, Transform parent = null) where T : Component
        {
            GameObject instance = await Addressables.InstantiateAsync(key, parent).ToUniTask();

            if (instance.TryGetComponent(out T component))
                return component;

            ReleaseInstance(instance);
            throw new InvalidOperationException($"Unable to instantiate {typeof(T).Name} with key {key}");
        }

        public void ReleaseInstance(GameObject instance)
        {
            if (instance != null)
                Addressables.ReleaseInstance(instance);
        }
    }
}