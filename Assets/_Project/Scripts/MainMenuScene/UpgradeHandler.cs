using System;
using System.Threading;
using _Project.Scripts.AssetLoader;
using _Project.Scripts.UI.Presenters;
using _Project.Scripts.UI.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.MainMenuScene
{
    public class UpgradeHandler : IDisposable
    {
        private readonly MainMenuView _menuView;
        private readonly Transform _canvasTransform;
        private readonly IAssetLoader _assetLoader;
        private readonly CancellationTokenSource _tokenSource;
        private IInstantiator _instantiator;

        private bool _isLoading;
        private MainUpgraderMenuView _upgraderMenuView;
        private MainUpgraderMenuPresenter _upgraderMenuPresenter;

        public UpgradeHandler(MainMenuView menuView, IAssetLoader assetLoader, Transform canvasTransform,
            IInstantiator instantiator)
        {
            _tokenSource = new CancellationTokenSource();
            _isLoading = false;
            _assetLoader = assetLoader;
            _instantiator = instantiator;
            _canvasTransform = canvasTransform;
            _menuView = menuView;

            _menuView.OnClickUpgrade += OpenUpgraderMenuView;
        }

        public void Dispose()
        {
            _tokenSource?.Clear();

            if (_upgraderMenuView != null)
            {
                _upgraderMenuPresenter?.Dispose();
                _assetLoader.ReleaseInstance(_upgraderMenuView.gameObject);
            }

            _menuView.OnClickUpgrade -= OpenUpgraderMenuView;
        }

        private void OpenUpgraderMenuView() =>
            OpenUpgraderMenuAsync().Forget();

        private async UniTaskVoid OpenUpgraderMenuAsync()
        {
            if (_isLoading)
                return;

            if (_upgraderMenuView == null)
            {
                _isLoading = true;
                CancellationToken token = _tokenSource.Token;
                MainUpgraderMenuView mainUpgraderMenuView =
                    await _assetLoader.InstantiateAsync<MainUpgraderMenuView>("MainUpgradeMenu", _canvasTransform); // TO DO магическая строка
                _isLoading = false;

                if (token.IsCancellationRequested)
                {
                    _assetLoader.ReleaseInstance(mainUpgraderMenuView.gameObject);
                    return;
                }

                _upgraderMenuView = mainUpgraderMenuView;
                _upgraderMenuPresenter =
                    _instantiator.Instantiate<MainUpgraderMenuPresenter>(new object[] { _upgraderMenuView });
            }

            _upgraderMenuPresenter.Show();
        }
    }
}