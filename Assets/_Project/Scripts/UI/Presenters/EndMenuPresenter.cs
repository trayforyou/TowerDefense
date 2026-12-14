using System;
using System.Threading;
using _Project.Scripts.Ads;
using _Project.Scripts.AssetLoader.AddressablesLoader;
using _Project.Scripts.Session;
using _Project.Scripts.UI.Views;
using Cysharp.Threading.Tasks;

namespace _Project.Scripts.UI.Presenters
{
    public class EndMenuPresenter : IDisposable
    {
        private readonly AsyncViewContainer<EndMenuView> _viewContainer;
        private readonly SessionCounter _sessionCounter;
        private readonly SceneChanger _sceneChanger;
        private readonly string _viewKey;
        private readonly IAdsService _adsService;

        private CancellationTokenSource _tokenSource;

        public EndMenuPresenter(SceneChanger sceneChanger, AsyncViewContainer<EndMenuView> viewContainer,
            AddressableKeysContainer keysContainer, SessionCounter sessionCounter, IAdsService adsService)
        {
            _adsService  = adsService;
            _sessionCounter  = sessionCounter;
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
            OnMenuClickedAsync().Forget();

        private async UniTaskVoid OnMenuClickedAsync()
        {
            _sessionCounter.Next();

            try
            {
                if (_sessionCounter.IsEven)
                    await _adsService.ShowInterstitialAsync().AttachExternalCancellation(_tokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            
            _sceneChanger.GoToMenu();
        }
    }
}