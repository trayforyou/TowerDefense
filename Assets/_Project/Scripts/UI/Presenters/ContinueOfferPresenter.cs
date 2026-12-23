using System;
using System.Threading;
using _Project.Scripts.Ads;
using _Project.Scripts.AssetLoader.AddressablesLoader;
using _Project.Scripts.UI.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.UI.Presenters
{
    public class ContinueOfferPresenter : IDisposable
    {
        private readonly AsyncViewContainer<ContinueOfferView> _viewContainer;
        private readonly IAdsService _adsService;
        private readonly AddressableKeysContainer _keys;

        private CancellationTokenSource _tokenSource;
        private bool _isWatchAd;

        public event Action<bool> OnMadeDecision;

        public ContinueOfferPresenter(AsyncViewContainer<ContinueOfferView> viewContainer,
            AddressableKeysContainer keys, IAdsService adsService)
        {
            _isWatchAd = false;
            _adsService = adsService;
            _keys = keys;
            _viewContainer = viewContainer;
            _tokenSource = new CancellationTokenSource();
        }

        public void Show() =>
            ShowAsync().Forget();

        private async UniTaskVoid ShowAsync()
        {
            Time.timeScale = 0f;
            if (_viewContainer.View == null)
            {
                if (await _viewContainer.TryInitializeInteractiveView(_keys.ContinueMenu, _tokenSource.Token) == false)
                {
                    OnMadeDecision?.Invoke(false);
                    return;
                }

                _viewContainer.View.OnDecline += Decline;
                _viewContainer.View.OnWatchAdClicked += WatchAd;
            }

            _viewContainer.View.Show();
        }

        private void WatchAd() =>
            WatchAdAsync().Forget();

        private async UniTaskVoid WatchAdAsync()
        {
            try
            {
                _isWatchAd = await _adsService.ShowRewardedAsync().AttachExternalCancellation(_tokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            _viewContainer.View.Hide();
            OnMadeDecision?.Invoke(_isWatchAd);
        }

        private void Decline()
        {
            _viewContainer.View.Hide();
            OnMadeDecision?.Invoke(false);
        }


        public void Dispose()
        {
            _tokenSource.Clear();

            if (_viewContainer.View != null)
            {
                _viewContainer.View.OnDecline -= Decline;
                _viewContainer.View.OnWatchAdClicked -= WatchAd;
            }
            
            _viewContainer?.Dispose();
        }
    }
}