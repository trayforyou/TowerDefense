using _Project.Scripts.Analytics;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.Session
{
    public class SceneChanger
    {
        private readonly string _mainMenuScene;
        private readonly GameInfoCollector _gameInfoCollector;

        public SceneChanger(string sceneName, GameInfoCollector gameInfoCollector)
        {
            _gameInfoCollector = gameInfoCollector;
            _mainMenuScene = sceneName;
        }

        public void ReloadScene()
        {
            _gameInfoCollector.RestartSession();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void GoToMenu()
        {
            _gameInfoCollector.ReturnedToMenu();
            SceneManager.LoadScene(_mainMenuScene);
        }
    }
}