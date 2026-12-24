using System;
using System.Threading;
using _Project.Scripts.Ads;
using _Project.Scripts.Analytics;
using _Project.Scripts.Analytics.Firebase;
using _Project.Scripts.AssetLoader;
using _Project.Scripts.UI.Presenters;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace _Project.Scripts.MainMenuScene
{
    public class GameStarter : MonoBehaviour
    {
        [SerializeField] private string _gameSceneName = "Game";
        [SerializeField] private LoadingScreen _loadingScreen;

        private IAdsService _adsService;
        private MainMenuPresenter _mainMenuPresenter;
        private MetaMoneyBank _metaMoneyBank;
        private FirebaseCreator _firebaseCreator;
        private BattleAssetsStorage _battleAssetsStorage;
        private MenuInfoCollector _menuInfoCollector;

        private void Awake()
        {
            _battleAssetsStorage.ReleaseAll();
            _loadingScreen.gameObject.SetActive(true);
            InitializeAll(this.GetCancellationTokenOnDestroy()).Forget();
        }

        private void OnDestroy()
        {
            if (_mainMenuPresenter != null)
                _mainMenuPresenter.OnLoadGame -= LoadGame;
        }

        [Inject]
        public void Construct(FirebaseCreator firebaseCreator, MetaMoneyBank metaMoneyBank,
            MainMenuPresenter mainMenuPresenter, BattleAssetsStorage battleAssetsStorage, IAdsService adsService,
            MenuInfoCollector menuInfoCollector)
        {
            _menuInfoCollector = menuInfoCollector;
            _adsService = adsService;
            _battleAssetsStorage = battleAssetsStorage;
            _metaMoneyBank = metaMoneyBank;
            _firebaseCreator = firebaseCreator;
            _mainMenuPresenter = mainMenuPresenter;
        }

        private async UniTaskVoid InitializeAll(CancellationToken token)
        {
            try
            {
                await UniTask.WhenAll(
                    _firebaseCreator.Initialize().AttachExternalCancellation(token),
                    _adsService.InitializeAsync().AttachExternalCancellation(token)
                );
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message);
            }
            finally
            {
                _mainMenuPresenter.OnLoadGame += LoadGame;
                _loadingScreen.gameObject.SetActive(false);
            }
        }

        private void LoadGame() =>
            LoadGameAsync(this.GetCancellationTokenOnDestroy()).Forget();

        private async UniTaskVoid LoadGameAsync(CancellationToken token)
        {
            if (_loadingScreen.gameObject.activeSelf)
                return;

            _loadingScreen.gameObject.SetActive(true);

            try
            {
                await _battleAssetsStorage.PreloadAsync().AttachExternalCancellation(token);
            }
            catch (OperationCanceledException)
            {
                _loadingScreen.gameObject.SetActive(false);
            }

            if (token.IsCancellationRequested)
            {
                _battleAssetsStorage.ReleaseAll();
                return;
            }

            _menuInfoCollector.StartGame(_metaMoneyBank.GetBalance());
            SceneManager.LoadScene(_gameSceneName);
        }
    }
}