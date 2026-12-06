using System;
using System.Threading;
using _Project.Scripts.AssetLoader;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Session
{
    public class EndMenuPresenter : IDisposable
    {
        private readonly IAssetLoader _assetLoader;
        private readonly SceneChanger _sceneChanger;
        private readonly Transform _canvasTransform;

        private CancellationTokenSource _tokenSource;
        private EndMenuViewer _viewer;
        private bool _isLoading;

        public EndMenuPresenter(IAssetLoader assetLoader, SceneChanger sceneChanger, Transform canvasTransform)
        {
            _isLoading = false;
            _assetLoader = assetLoader;
            _sceneChanger = sceneChanger;
            _canvasTransform = canvasTransform;
            _tokenSource = new CancellationTokenSource();
        }

        public void Dispose()
        {
            _tokenSource?.Clear();

            if (_viewer != null)
            {
                _viewer.ButtonMenuClicked -= OnMenuClicked;
                _viewer.ButtonRestartClicked -= OnRestartClicked;
                _assetLoader.ReleaseInstance(_viewer.gameObject);
            }
        }

        public void Show(int waves, int enemies, int reward) =>
            ShowAsync(waves, enemies, reward).Forget();

        private async UniTaskVoid ShowAsync(int waves, int enemies, int reward)
        {
            if (_isLoading || _viewer != null)
                return;

            CancellationToken token = _tokenSource.Token;
            _isLoading = true;
            EndMenuViewer viewer =
                await _assetLoader.InstantiateAsync<EndMenuViewer>("EndMenuViewer", _canvasTransform);
            _isLoading = false;

            if (token.IsCancellationRequested)
            {
                _assetLoader.ReleaseInstance(viewer.gameObject);
                return;
            }

            _viewer = viewer;
            _viewer.ButtonMenuClicked += OnMenuClicked;
            _viewer.ButtonRestartClicked += OnRestartClicked;
            _viewer.SetValue(waves, enemies, reward);
            _viewer.Show();
        }

        private void OnRestartClicked() =>
            _sceneChanger.ReloadScene();

        private void OnMenuClicked() =>
            _sceneChanger.GoToMenu();
    }
}