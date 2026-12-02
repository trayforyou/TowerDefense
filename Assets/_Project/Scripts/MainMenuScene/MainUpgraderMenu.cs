using System;
using System.Collections.Generic;
using _Project.Scripts.ScriptableObjects;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Project.Scripts.MainMenuScene
{
    public class MainUpgraderMenu : GameInteractionMenu
    {
        [SerializeField] private Button _closeMenu;
        [SerializeField] private CardButton _buttonCastleHealth;
        [SerializeField] private CardButton _buttonCastleSpeed;
        [SerializeField] private CardButton _buttonCastleDamage;
        [SerializeField] private CardButton _buttonTowerSpeed;
        [SerializeField] private CardButton _buttonTowerDamage;

        private Dictionary<MetaUpgradeType, CardButton> _cardButtons;

        public event Action OnClickCloseMenu;
        public event Action<MetaUpgradeType> OnClickUpgrade;

        protected override void OnDestroy() =>
            UnSubscribeAll();

        [Inject]
        public void Construct(LevelConfig levelConfig)
        {
            _buttonCastleHealth.Initialize(levelConfig.CastleHealthUpCost);
            _buttonCastleSpeed.Initialize(levelConfig.CastleSpeedUpCost);
            _buttonCastleDamage.Initialize(levelConfig.CastleDamageUpCost);
            _buttonTowerSpeed.Initialize(levelConfig.TowerSpeedUpCost);
            _buttonTowerDamage.Initialize(levelConfig.TowerDamageUpCost);
            InitializeCardButtons();
            SubscribeAll();
        }

        private CardButton GetCardButton(MetaUpgradeType type)
        {
            if (!_cardButtons.TryGetValue(type, out var button))
                throw new ArgumentException($"Нет кнопки с типом {type.ToString()}");

            return button;
        }

        public void SetLevel(MetaUpgradeType type, int level, float growthMultiplier) =>
            GetCardButton(type).SetLevel(level, growthMultiplier);

        public void SetCanBuy(MetaUpgradeType type, bool value) =>
            GetCardButton(type).SetCanBuy(value);

        private void InitializeCardButtons()
        {
            _cardButtons = new();
            _cardButtons[MetaUpgradeType.CastleHealth] = _buttonCastleHealth;
            _cardButtons[MetaUpgradeType.CastleSpeed] = _buttonCastleSpeed;
            _cardButtons[MetaUpgradeType.CastleDamage] = _buttonCastleDamage;
            _cardButtons[MetaUpgradeType.TowerSpeed] = _buttonTowerSpeed;
            _cardButtons[MetaUpgradeType.TowerDamage] = _buttonTowerDamage;
        }

        private void ButtonCastleHealthClick() =>
            OnClickUpgrade?.Invoke(MetaUpgradeType.CastleHealth);
        
        private void ButtonCastleSpeedClick() =>
            OnClickUpgrade?.Invoke(MetaUpgradeType.CastleSpeed);
        
        private void ButtonCastleDamageClick() =>
            OnClickUpgrade?.Invoke(MetaUpgradeType.CastleDamage);

        private void ButtonTowerSpeedClick() =>
            OnClickUpgrade?.Invoke(MetaUpgradeType.TowerSpeed);

        private void ButtonTowerDamageClick() =>
            OnClickUpgrade?.Invoke(MetaUpgradeType.TowerDamage);

        private void ButtonCloseMenuClick() =>
            OnClickCloseMenu?.Invoke();
        
        private void SubscribeAll()
        {
            _buttonCastleHealth.OnClick += ButtonCastleHealthClick;
            _buttonCastleSpeed.OnClick += ButtonCastleSpeedClick;
            _buttonCastleDamage.OnClick += ButtonCastleDamageClick;
            _buttonTowerSpeed.OnClick += ButtonTowerSpeedClick;
            _buttonTowerDamage.OnClick += ButtonTowerDamageClick;
            _closeMenu.onClick.AddListener(ButtonCloseMenuClick);
        }

        private void UnSubscribeAll()
        {
            _buttonCastleHealth.OnClick -= ButtonCastleHealthClick;
            _buttonCastleSpeed.OnClick -= ButtonCastleSpeedClick;
            _buttonCastleDamage.OnClick -= ButtonCastleDamageClick;
            _buttonTowerSpeed.OnClick -= ButtonTowerSpeedClick;
            _buttonTowerDamage.OnClick -= ButtonTowerDamageClick;
            _closeMenu.onClick.RemoveListener(ButtonCloseMenuClick);
        }
    }
}