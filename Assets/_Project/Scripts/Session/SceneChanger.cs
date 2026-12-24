using _Project.Scripts.Analytics;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.Session
{
    public class SceneChanger
    {
        private readonly string _mainMenuScene;
        private readonly GameInfoHub _gameInfoHub;

        public SceneChanger(string sceneName, GameInfoHub gameInfoHub)
        {
            _gameInfoHub = gameInfoHub;
            _mainMenuScene = sceneName;
        }

        public void ReloadScene()
        {
            _gameInfoHub.RestartSession();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void GoToMenu()
        {
            _gameInfoHub.ReturnedToMenu();
            SceneManager.LoadScene(_mainMenuScene);
        }
    }
}