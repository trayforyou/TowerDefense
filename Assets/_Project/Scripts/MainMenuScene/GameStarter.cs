using System;
using System.Threading;
using _Project.Scripts.Analytics.Firebase;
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

        private MainMenuPresenter _mainMenuPresenter;
        private MetaMoneyBank _metaMoneyBank;
        private FirebaseCreator _firebaseCreator;

        public event Action<int> OnGameStarted;

        private void Awake()
        {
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
            MainMenuPresenter mainMenuPresenter)
        {
            _metaMoneyBank = metaMoneyBank;
            _firebaseCreator = firebaseCreator;
            _mainMenuPresenter = mainMenuPresenter;
        }

        private async UniTaskVoid InitializeAll(CancellationToken token)
        {
            try
            {
                await _firebaseCreator.Initialize().AttachExternalCancellation(token);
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

        private void LoadGame()
        {
            OnGameStarted?.Invoke(_metaMoneyBank.GetBalance());
            SceneManager.LoadScene(_gameSceneName);
        }
    }
}