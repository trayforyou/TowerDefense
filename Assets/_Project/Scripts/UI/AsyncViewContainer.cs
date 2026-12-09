using System;
using System.Threading;
using _Project.Scripts.AssetLoader;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.UI
{
    public class AsyncViewContainer<T> : IDisposable where T : GameInteractableMenu
    {
        private readonly IAssetLoader _assetLoader;
        private readonly Transform _canvasTransform;
        
        private bool _isLoading;
        private T _view;

        public T View => _view;

        public AsyncViewContainer(IAssetLoader assetLoader, Transform canvasTransform)
        {
            _canvasTransform = canvasTransform;
            _isLoading = false;
            _assetLoader = assetLoader;
        }

        public async UniTask<bool> TryInitializeInteractiveView(string key, CancellationToken token)
        {
            if (_view != null)
                return false;

            if (_isLoading)
                return false;

            _isLoading = true;
            T view = await _assetLoader.InstantiateAsync<T>(key, _canvasTransform);
            _isLoading = false;

            if (token.IsCancellationRequested)
            {
                _assetLoader.ReleaseInstance(view.gameObject);
                return false;
            }

            _view = view;
            return true;
        }

        public void Dispose()
        {
            if (_view != null)
                _assetLoader.ReleaseInstance(_view.gameObject);
        }
    }
}