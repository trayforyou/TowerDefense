using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.AssetLoader
{
    public interface IAssetLoader
    {
        public UniTask<T> InstantiateAsync<T>(string key, Transform parent = null) where T : Component;
        public UniTask<T> LoadAssetAsync<T>(string key) where T : Component;
        public void ReleaseInstance(GameObject instance);
        public void ReleaseAsset(GameObject asset);

        
    }
}