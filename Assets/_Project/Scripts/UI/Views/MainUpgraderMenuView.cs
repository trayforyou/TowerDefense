using System;
using System.Collections.Generic;
using _Project.Scripts.ScriptableObjects;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace _Project.Scripts.UI.Views
{
    public class MainUpgraderMenuView : GameInteractableMenu
    {
        [SerializeField] private Button _closeMenu;
        [FormerlySerializedAs("_buttonCastleHealth")] [SerializeField] private CardButtonView buttonViewCastleHealth;
        [FormerlySerializedAs("_buttonCastleSpeed")] [SerializeField] private CardButtonView buttonViewCastleSpeed;
        [FormerlySerializedAs("_buttonCastleDamage")] [SerializeField] private CardButtonView buttonViewCastleDamage;
        [FormerlySerializedAs("_buttonTowerSpeed")] [SerializeField] private CardButtonView buttonViewTowerSpeed;
        [FormerlySerializedAs("_buttonTowerDamage")] [SerializeField] private CardButtonView buttonViewTowerDamage;

        private Dictionary<MetaUpgradeType, CardButtonView> _cardButtons;

        public event Action OnClickCloseMenu;
        public event Action<MetaUpgradeType> OnClickUpgrade;

        protected void OnDestroy() =>
            UnSubscribeAll();

        [Inject]
        public void Construct(LevelConfig levelConfig)
        {
            buttonViewCastleHealth.Initialize(levelConfig.CastleHealthUpCost);
            buttonViewCastleSpeed.Initialize(levelConfig.CastleSpeedUpCost);
            buttonViewCastleDamage.Initialize(levelConfig.CastleDamageUpCost);
            buttonViewTowerSpeed.Initialize(levelConfig.TowerSpeedUpCost);
            buttonViewTowerDamage.Initialize(levelConfig.TowerDamageUpCost);
            InitializeCardButtons();
            SubscribeAll();
        }

        private CardButtonView GetCardButton(MetaUpgradeType type)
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
            _cardButtons[MetaUpgradeType.CastleHealth] = buttonViewCastleHealth;
            _cardButtons[MetaUpgradeType.CastleSpeed] = buttonViewCastleSpeed;
            _cardButtons[MetaUpgradeType.CastleDamage] = buttonViewCastleDamage;
            _cardButtons[MetaUpgradeType.TowerSpeed] = buttonViewTowerSpeed;
            _cardButtons[MetaUpgradeType.TowerDamage] = buttonViewTowerDamage;
        }

        private void ButtonViewCastleHealthClick() =>
            OnClickUpgrade?.Invoke(MetaUpgradeType.CastleHealth);
        
        private void ButtonViewCastleSpeedClick() =>
            OnClickUpgrade?.Invoke(MetaUpgradeType.CastleSpeed);
        
        private void ButtonViewCastleDamageClick() =>
            OnClickUpgrade?.Invoke(MetaUpgradeType.CastleDamage);

        private void ButtonViewTowerSpeedClick() =>
            OnClickUpgrade?.Invoke(MetaUpgradeType.TowerSpeed);

        private void ButtonViewTowerDamageClick() =>
            OnClickUpgrade?.Invoke(MetaUpgradeType.TowerDamage);

        private void ButtonCloseMenuClick() =>
            OnClickCloseMenu?.Invoke();
        
        private void SubscribeAll()
        {
            buttonViewCastleHealth.OnClick += ButtonViewCastleHealthClick;
            buttonViewCastleSpeed.OnClick += ButtonViewCastleSpeedClick;
            buttonViewCastleDamage.OnClick += ButtonViewCastleDamageClick;
            buttonViewTowerSpeed.OnClick += ButtonViewTowerSpeedClick;
            buttonViewTowerDamage.OnClick += ButtonViewTowerDamageClick;
            _closeMenu.onClick.AddListener(ButtonCloseMenuClick);
        }

        private void UnSubscribeAll()
        {
            buttonViewCastleHealth.OnClick -= ButtonViewCastleHealthClick;
            buttonViewCastleSpeed.OnClick -= ButtonViewCastleSpeedClick;
            buttonViewCastleDamage.OnClick -= ButtonViewCastleDamageClick;
            buttonViewTowerSpeed.OnClick -= ButtonViewTowerSpeedClick;
            buttonViewTowerDamage.OnClick -= ButtonViewTowerDamageClick;
            _closeMenu.onClick.RemoveListener(ButtonCloseMenuClick);
        }
    }
}