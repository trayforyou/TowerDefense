using System;
using System.Collections.Generic;
using _Project.Scripts.ScriptableObjects;
using _Project.Scripts.UI.Views;

namespace _Project.Scripts.UI.Presenters
{
    public class MainUpgraderMenuPresenter : IDisposable
    {
        private readonly MainUpgraderMenuView _menuView;
        private readonly MetaLevelController _levelController;
        private readonly MainGrowthCalculator _calculator;
        private readonly MetaMoneyBank _bank;
        private readonly IReadOnlyDictionary<MetaUpgradeType, int> _upgradePrices;

        public MainUpgraderMenuPresenter(MainUpgraderMenuView mainUpgraderMenuView, MetaLevelController metaLevelController,
            MainGrowthCalculator mainGrowthCalculator, MetaMoneyBank metaMoneyBank, LevelConfig levelConfig)
        {
            _upgradePrices = levelConfig.UpgradePrices;
            _menuView = mainUpgraderMenuView;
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
            _menuView.Show();
        }

        private void CloseMenuView() =>
            _menuView.Hide();

        private void ChangeOpportunitiesBuy(int count)
        {
            foreach (var pair in _upgradePrices)
                _menuView.SetCanBuy(pair.Key, count >= pair.Value);
        }

        private void SubscribeUpgraderMenu()
        {
            _menuView.OnClickCloseMenu += CloseMenuView;
            _menuView.OnClickUpgrade += Upgrade;
            _levelController.OnLevelChanged += ChangeLevel;
            _bank.OnValueChanged += ChangeOpportunitiesBuy;
        }

        private void UnsubscribeUpgraderMenu()
        {
            _menuView.OnClickCloseMenu -= CloseMenuView;
            _menuView.OnClickUpgrade -= Upgrade;
            _levelController.OnLevelChanged -= ChangeLevel;
            _bank.OnValueChanged -= ChangeOpportunitiesBuy;
        }

        private void Upgrade(MetaUpgradeType type)
        {
            if (_bank.TryGetMoney(_upgradePrices[type]))
                _levelController.UpLevel(type);
        }

        private void ChangeLevel(MetaUpgradeType type, int level) =>
            _menuView.SetLevel(type, level, _calculator.GetMultiply(type, level));
    }
}