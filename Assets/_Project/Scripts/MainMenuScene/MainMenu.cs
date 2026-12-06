using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.MainMenuScene
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button _start;
        [SerializeField] private Button _upgrade;
        [SerializeField] private TextMeshProUGUI _metaCoins;

        private bool _isInitialized;
        
        public event Action TriedLoadGame;
        public event Action OnClickUpgrade;

        private void OnDestroy()
        {
            _start.onClick.RemoveListener(ClickButtonStart);
            _upgrade.onClick.RemoveListener(ClickButtonUpgrade);
        }

        public void Initialize()
        {
            if (_isInitialized)
                throw new InvalidOperationException($"{this.name} уже инициализирован");

            _isInitialized = true;
            _start.onClick.AddListener(ClickButtonStart);
            _upgrade.onClick.AddListener(ClickButtonUpgrade);
        }

        public void ChangeValue(string value) =>
            _metaCoins.text = value;

        private void ClickButtonStart() =>
            TriedLoadGame?.Invoke();

        private void ClickButtonUpgrade() =>
            OnClickUpgrade?.Invoke();
    }
}