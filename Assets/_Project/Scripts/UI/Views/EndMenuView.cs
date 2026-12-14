using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.UI.Views
{
    public class EndMenuView : GameInteractableMenu
    {
        [SerializeField] private Button _restart;
        [SerializeField] private Button _menu;
        [SerializeField] private TextMeshProUGUI _waves;
        [SerializeField] private TextMeshProUGUI _enemiesKilled;
        [SerializeField] private TextMeshProUGUI _moneyPerSession; 

        private string _wavesText;
        private string _enemiesKilledText;
        private string _moneyPerSessionText;

        public event Action ButtonRestartClicked;
        public event Action ButtonMenuClicked;

        protected override void Awake()
        {
            base.Awake();
            
            _wavesText = _waves.text;
            _enemiesKilledText = _enemiesKilled.text;
            _moneyPerSessionText = _moneyPerSession.text;
            _restart.onClick.AddListener(RestartScene);
            _menu.onClick.AddListener(GoToMenu);

            Hide();
        }

        private void OnDestroy()
        {
            _restart.onClick.RemoveListener(RestartScene);
            _menu.onClick.RemoveListener(GoToMenu);
        }

        private void SetButtonInteractable(bool interactable)
        {
            _restart.interactable = interactable;
            _menu.interactable = interactable;
        }

        public void SetValue(int waves, int enemies, int currency)
        {
            _waves.text = _wavesText + waves;
            _enemiesKilled.text = _enemiesKilledText + enemies;
            _moneyPerSession.text = _moneyPerSessionText + currency;
        }

        public override void Show()
        {
            SetButtonInteractable(true);
            base.Show();
        }

        private void RestartScene()
        {
            SetButtonInteractable(false);
            ButtonRestartClicked?.Invoke();
        }

        private void GoToMenu()
        {
            SetButtonInteractable(false);
            ButtonMenuClicked?.Invoke();
        }
    }
}