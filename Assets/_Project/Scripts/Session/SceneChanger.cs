using System;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.Session
{
    public class SceneChanger
    {
        private readonly string _mainMenuScene;

        public event Action SceneRestarted;
        public event Action ReturnedToMenu;

        public SceneChanger(string sceneName) => 
            _mainMenuScene = sceneName;

        public void ReloadScene()
        {
            SceneRestarted?.Invoke();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void GoToMenu()
        {
            ReturnedToMenu?.Invoke();
            SceneManager.LoadScene(_mainMenuScene);
        }
    }
}