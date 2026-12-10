using System;
using System.Threading;
using _Project.Scripts.AssetLoader.AddressablesLoader;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Session;
using _Project.Scripts.UI.Views;
using Cysharp.Threading.Tasks;

namespace _Project.Scripts.UI.Presenters
{
    public class CastleUpgradePresenter : IDisposable
    {
        private readonly CastleUpper _castleUpper;
        private readonly Wallet _wallet;
        private readonly CancellationTokenSource _tokenSource;
        private readonly AsyncViewContainer<CastleUpgradeMenuView> _viewContainer;
        private readonly string _keyView;

        public bool IsActive => _viewContainer.View != null && _viewContainer.View.IsActive;

        public CastleUpgradePresenter(CastleUpper castleUpper, Wallet wallet,
            AsyncViewContainer<CastleUpgradeMenuView> viewContainer, AddressableKeysContainer keysContainer)
        {
            _keyView = keysContainer.GameUpgradeMenu;
            _tokenSource = new CancellationTokenSource();
            _wallet = wallet;
            _castleUpper = castleUpper;
            _viewContainer = viewContainer;

            SubscribeAll();
        }

        public void Dispose()
        {
            _tokenSource.Clear();
            UnSubscribeAll();

            if (_viewContainer.View != null)
            {
                _viewContainer.View.TriedUpHealth -= UpCastleHealth;
                _viewContainer.View.TriedUpForce -= UpCastleForce;
                _viewContainer.View.TriedUpSpeed -= UpCastleSpeed;
            }

            _viewContainer?.Dispose();
        }

        public void TurnOff()
        {
            if (_viewContainer.View != null)
                _viewContainer.View.Hide();
        }

        public void Activate() =>
            ActivateAsync().Forget();

        private void ChangeCostUpgradeHealth(int cost)
        {
            if (_viewContainer.View != null)
                _viewContainer.View.ChangeCostUpgradeHealth(cost);
        }

        private void ChangeCostUpgradeSpeed(int cost)
        {
            if (_viewContainer.View != null)
                _viewContainer.View.ChangeCostUpgradeSpeed(cost);
        }

        private void ChangeCostUpgradeForce(int cost)
        {
            if (_viewContainer.View != null)
                _viewContainer.View.ChangeCostUpgradeForce(cost);
        }

        private async UniTaskVoid ActivateAsync()
        {
            if (_viewContainer.View == null)
            {
                if (await _viewContainer.TryInitializeInteractiveView(_keyView, _tokenSource.Token) == false)
                    return;

                _viewContainer.View.TriedUpHealth += UpCastleHealth;
                _viewContainer.View.TriedUpForce += UpCastleForce;
                _viewContainer.View.TriedUpSpeed += UpCastleSpeed;
            }

            UpdatePrices();
            _wallet.RefreshInfo();
            _viewContainer.View.Show();
        }

        private void UpdatePrices()
        {
            _viewContainer.View.ChangeCostUpgradeHealth(_castleUpper.GetHealthUpgradeCost());
            _viewContainer.View.ChangeCostUpgradeSpeed(_castleUpper.GetSpeedUpgradeCost());
            _viewContainer.View.ChangeCostUpgradeForce(_castleUpper.GetForceUpgradeCost());
        }

        private void ChangeOpportunitiesBuy(int count)
        {
            if (_viewContainer.View == null)
                return;

            _viewContainer.View.SetCanUpHealth(count >= _castleUpper.GetHealthUpgradeCost());
            _viewContainer.View.SetCanUpSpeed(count >= _castleUpper.GetSpeedUpgradeCost());
            _viewContainer.View.SetCanUpForce(count >= _castleUpper.GetForceUpgradeCost());
        }

        private void SubscribeAll()
        {
            _castleUpper.OnUpgradeComplete += TurnOff;
            _castleUpper.HealthCostChanged += ChangeCostUpgradeHealth;
            _castleUpper.ForceCostChanged += ChangeCostUpgradeForce;
            _castleUpper.SpeedCostChanged += ChangeCostUpgradeSpeed;
            _wallet.ValueChanged += ChangeOpportunitiesBuy;
        }

        private void UnSubscribeAll()
        {
            _castleUpper.OnUpgradeComplete -= TurnOff;
            _castleUpper.HealthCostChanged -= ChangeCostUpgradeHealth;
            _castleUpper.ForceCostChanged -= ChangeCostUpgradeForce;
            _castleUpper.SpeedCostChanged -= ChangeCostUpgradeSpeed;
            _wallet.ValueChanged -= ChangeOpportunitiesBuy;
        }

        private void UpCastleHealth() =>
            _castleUpper.UpCastleHealth();

        private void UpCastleForce() =>
            _castleUpper.UpCastleForce();

        private void UpCastleSpeed() =>
            _castleUpper.UpCastleSpeed();
    }
}