using System;
using System.Collections.Generic;
using _Project.Scripts.ScriptableObjects;

namespace _Project.Scripts.MainMenuScene
{
    public class MainUpgraderMenuPresenter : IDisposable
    {
        private MainUpgraderMenu _menu;
        private MetaLevelController _levelController;
        private MainGrowthCalculator _calculator;
        private MetaMoneyBank _bank;
        private readonly IReadOnlyDictionary<MetaUpgradeType, int> _upgradePrices;

        public MainUpgraderMenuPresenter(MainUpgraderMenu mainUpgraderMenu, MetaLevelController metaLevelController,
            MainGrowthCalculator mainGrowthCalculator, MetaMoneyBank metaMoneyBank, LevelConfig levelConfig)
        {
            _upgradePrices = levelConfig.UpgradePrices;
            _menu = mainUpgraderMenu;
            _levelController = metaLevelController;
            _calculator = mainGrowthCalculator;
            _bank = metaMoneyBank;
            SubscribeUpgraderMenu();
        }

        public void Dispose() =>
            UnsubscribeUpgraderMenu();

        public void Show()
        {
            ChangeOpportunitiesBuy(_bank.GetBalance());
            _levelController.InvokeAllLevels();
            _menu.Show();
        }

        private void CloseMenu() =>
            _menu.Hide();

        private void ChangeOpportunitiesBuy(int count)
        {
            foreach (var pair in _upgradePrices)
                _menu.SetCanBuy(pair.Key, count >= pair.Value);
        }

        private void SubscribeUpgraderMenu()
        {
            _menu.OnClickCloseMenu += CloseMenu;
            _menu.OnClickUpgrade += Upgrade;
            _levelController.OnLevelChanged += ChangeLevel;
            _bank.OnValueChanged += ChangeOpportunitiesBuy;
        }

        private void UnsubscribeUpgraderMenu()
        {
            _menu.OnClickCloseMenu -= CloseMenu;
            _menu.OnClickUpgrade -= Upgrade;
            _levelController.OnLevelChanged -= ChangeLevel;
            _bank.OnValueChanged -= ChangeOpportunitiesBuy;
        }

        private void Upgrade(MetaUpgradeType type)
        {
            if (_bank.TryGetMoney(_upgradePrices[type]))
                _levelController.UpLevel(type);
        }

        private void ChangeLevel(MetaUpgradeType type, int level) =>
            _menu.SetLevel(type, level, _calculator.GetMultiply(type, level));
    }
}