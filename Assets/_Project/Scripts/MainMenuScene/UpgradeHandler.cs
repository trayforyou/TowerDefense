using System;
using System.Threading;
using _Project.Scripts.AssetLoader.AddressablesLoader;
using _Project.Scripts.UI;
using _Project.Scripts.UI.Presenters;
using _Project.Scripts.UI.Views;
using Cysharp.Threading.Tasks;
using Zenject;

namespace _Project.Scripts.MainMenuScene
{
    public class UpgradeHandler : IDisposable
    {
        private readonly MainMenuView _menuView;
        private readonly CancellationTokenSource _tokenSource;
        private IInstantiator _instantiator;

        private MainUpgraderMenuPresenter _upgraderMenuPresenter;
        private readonly AsyncViewContainer<MainUpgraderMenuView> _viewContainer;
        private readonly string _keyView;

        public UpgradeHandler(MainMenuView menuView, IInstantiator instantiator,
            AsyncViewContainer<MainUpgraderMenuView> viewContainer, AddressableKeysContainer keysContainer)
        {
            _keyView = keysContainer.MainUpgradeMenu;
            _viewContainer = viewContainer;
            _tokenSource = new CancellationTokenSource();
            _instantiator = instantiator;
            _menuView = menuView;

            _menuView.OnClickUpgrade += OpenUpgraderMenuView;
        }

        public void Dispose()
        {
            _tokenSource?.Clear();

            if (_viewContainer.View != null)
            {
                _upgraderMenuPresenter?.Dispose();
                _viewContainer?.Dispose();
            }

            _menuView.OnClickUpgrade -= OpenUpgraderMenuView;
        }

        private void OpenUpgraderMenuView() =>
            OpenUpgraderMenuAsync().Forget();

        private async UniTaskVoid OpenUpgraderMenuAsync()
        {
            if (_viewContainer.View == null)
            {
                if (await _viewContainer.TryInitializeInteractiveView(_keyView, _tokenSource.Token) == false)
                    return;

                _upgraderMenuPresenter =
                    _instantiator.Instantiate<MainUpgraderMenuPresenter>(new object[] { _viewContainer.View });
            }

            _upgraderMenuPresenter.Show();
        }
    }
}