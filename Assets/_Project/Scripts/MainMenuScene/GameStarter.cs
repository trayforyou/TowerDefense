using System;
using System.Threading;
using _Project.Scripts.Analytics.Firebase;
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

        private MainMenu _startMenu;
        private MetaMoneyBank _metaMoneyBank;
        private FirebaseCreator _firebaseCreator;

        public event Action<int> OnGameStarted;

        private void Awake()
        {
            _loadingScreen.gameObject.SetActive(true);
            InitializeAll(this.GetCancellationTokenOnDestroy()).Forget();
        }

        [Inject]
        public void Construct(FirebaseCreator firebaseCreator, MetaMoneyBank metaMoneyBank, MainMenu mainMenu)
        {
            _startMenu = mainMenu;
            _metaMoneyBank = metaMoneyBank;
            _firebaseCreator = firebaseCreator;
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
                _startMenu.Initialize(_metaMoneyBank);
                _startMenu.TriedLoadGame += LoadGame;
                _loadingScreen.gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            _startMenu.TriedLoadGame -= LoadGame;
        }

        private void LoadGame()
        {
            OnGameStarted?.Invoke(_metaMoneyBank.GetBalance());
            SceneManager.LoadScene(_gameSceneName);
        }
    }
}