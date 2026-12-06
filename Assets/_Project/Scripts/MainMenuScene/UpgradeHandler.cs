using System;
using System.Threading;
using _Project.Scripts.AssetLoader;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.MainMenuScene
{
    //TO DO Класс слишком жирный. Разбить ? 
    public class UpgradeHandler : IDisposable
    {
        private readonly MainMenu _menu;
        private readonly Transform _canvasTransform;
        private readonly IAssetLoader _assetLoader;
        private readonly CancellationTokenSource _tokenSource;
        private IInstantiator _instantiator;

        private bool _isLoading;
        private MainUpgraderMenu _upgraderMenu; // TO DO MainUpgraderMenu не добавляется в конструктор
        private MainUpgraderMenuPresenter _upgraderMenuPresenter;

        public UpgradeHandler(MainMenu menu, IAssetLoader assetLoader, Transform canvasTransform,
            IInstantiator instantiator)
        {
            _tokenSource = new CancellationTokenSource();
            _isLoading = false;
            _assetLoader = assetLoader;
            _instantiator = instantiator;
            _canvasTransform = canvasTransform;
            _menu = menu;

            _menu.OnClickUpgrade += OpenUpgraderMenu;
        }

        public void Dispose()
        {
            _tokenSource?.Clear();

            if (_upgraderMenu != null)
            {
                _upgraderMenuPresenter?.Dispose();
                _assetLoader.ReleaseInstance(_upgraderMenu.gameObject);
            }

            _menu.OnClickUpgrade -= OpenUpgraderMenu;
        }

        private void OpenUpgraderMenu() =>
            OpenUpgraderMenuAsync().Forget();

        private async UniTaskVoid OpenUpgraderMenuAsync()
        {
            if (_isLoading)
                return;

            if (_upgraderMenu == null)
            {
                _isLoading = true;
                CancellationToken token = _tokenSource.Token;
                MainUpgraderMenu mainUpgraderMenu =
                    await _assetLoader.InstantiateAsync<MainUpgraderMenu>("MainUpgradeMenu", _canvasTransform);
                _isLoading = false;

                if (token.IsCancellationRequested)
                {
                    _assetLoader.ReleaseInstance(mainUpgraderMenu.gameObject);
                    return;
                }

                _upgraderMenu = mainUpgraderMenu;
                _upgraderMenuPresenter =
                    _instantiator.Instantiate<MainUpgraderMenuPresenter>(new object[] { _upgraderMenu });
            }

            _upgraderMenuPresenter.Show();
        }
    }
}