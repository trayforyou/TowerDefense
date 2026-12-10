using System;
using System.Threading;
using _Project.Scripts.AssetLoader.AddressablesLoader;
using _Project.Scripts.Session;
using _Project.Scripts.UI.Views;
using Cysharp.Threading.Tasks;

namespace _Project.Scripts.UI.Presenters
{
    public class EndMenuPresenter : IDisposable
    {
        private readonly AsyncViewContainer<EndMenuViewer> _viewContainer;
        private readonly SceneChanger _sceneChanger;
        private readonly string _viewKey;

        private CancellationTokenSource _tokenSource;

        public EndMenuPresenter(SceneChanger sceneChanger, AsyncViewContainer<EndMenuViewer> viewContainer, AddressableKeysContainer keysContainer)
        {
            _viewKey = keysContainer.EndMenuViewer;
            _viewContainer = viewContainer;
            _sceneChanger = sceneChanger;
            _tokenSource = new CancellationTokenSource();
        }

        public void Dispose()
        {
            _tokenSource?.Clear();

            if (_viewContainer.View != null)
            {
                _viewContainer.View.ButtonMenuClicked -= OnMenuClicked;
                _viewContainer.View.ButtonRestartClicked -= OnRestartClicked;
            }

            _viewContainer?.Dispose();
        }

        public void Show(int waves, int enemies, int reward) =>
            ShowAsync(waves, enemies, reward).Forget();

        private async UniTaskVoid ShowAsync(int waves, int enemies, int reward)
        {
            if (_viewContainer.View == null)
            {
                if (await _viewContainer.TryInitializeInteractiveView(_viewKey, _tokenSource.Token) == false)
                    return;

                _viewContainer.View.ButtonMenuClicked += OnMenuClicked;
                _viewContainer.View.ButtonRestartClicked += OnRestartClicked;
            }

            _viewContainer.View.SetValue(waves, enemies, reward);
            _viewContainer.View.Show();
        }

        private void OnRestartClicked() =>
            _sceneChanger.ReloadScene();

        private void OnMenuClicked() =>
            _sceneChanger.GoToMenu();
    }
}