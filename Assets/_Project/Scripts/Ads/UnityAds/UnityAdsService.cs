using _Project.Scripts.ScriptableObjects;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Advertisements;

namespace _Project.Scripts.Ads.UnityAds
{
    public class UnityAdsService : IAdsService, IUnityAdsInitializationListener, IUnityAdsLoadListener,
        IUnityAdsShowListener
    {
        private readonly AdsConfig _adsConfig;

        private UniTaskCompletionSource _initializationCompletionSource;
        private UniTaskCompletionSource<bool> _rewardedCompletionSource;
        private UniTaskCompletionSource _interstitialCompletionSource;

        public UnityAdsService(AdsConfig adsConfig) =>
            _adsConfig = adsConfig;

        public async UniTask InitializeAsync()
        {
            if (Advertisement.isInitialized || !Advertisement.isSupported)
                return;

            _initializationCompletionSource = new UniTaskCompletionSource();
            Advertisement.Initialize(_adsConfig.AndroidGameId, _adsConfig.TestMode, this);
            await _initializationCompletionSource.Task;
        }

        public async UniTask<bool> ShowRewardedAsync()
        {
            if (!Advertisement.isInitialized)
                return false;

            _rewardedCompletionSource = new UniTaskCompletionSource<bool>();
            Advertisement.Show(_adsConfig.RewardedAdUnitId, this);

            return await _rewardedCompletionSource.Task;
        }

        public async UniTask ShowInterstitialAsync()
        {
            if (!Advertisement.isInitialized)
                return;

            _interstitialCompletionSource = new UniTaskCompletionSource();
            Advertisement.Show(_adsConfig.InterstitialAdUnitId, this);

            await _interstitialCompletionSource.Task;
        }

        public void OnInitializationComplete()
        {
            _initializationCompletionSource?.TrySetResult();
            Advertisement.Load(_adsConfig.RewardedAdUnitId, this);
            Advertisement.Load(_adsConfig.InterstitialAdUnitId, this);
        }

        public void OnInitializationFailed(UnityAdsInitializationError error, string message)
        {
            Debug.LogError(message);
            _initializationCompletionSource?.TrySetResult();
        }

        public void OnUnityAdsAdLoaded(string placementId)
        {}

        public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message) =>
            Debug.LogError($"Failed to load {placementId}: {error} - {message}");

        public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
        {
            Debug.LogError($"Failed to show {placementId}: {error} - {message}");

            if (placementId == _adsConfig.RewardedAdUnitId)
                _rewardedCompletionSource?.TrySetResult(false);
            else
                _interstitialCompletionSource?.TrySetResult();

            Advertisement.Load(placementId, this);
        }

        public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
        {
            if (placementId == _adsConfig.RewardedAdUnitId)
                _rewardedCompletionSource?.TrySetResult(showCompletionState == UnityAdsShowCompletionState.COMPLETED);
            else
                _interstitialCompletionSource?.TrySetResult();

            Advertisement.Load(placementId, this);
        }

        public void OnUnityAdsShowStart(string placementId)
        {
        }

        public void OnUnityAdsShowClick(string placementId)
        {
        }
    }
}