using System;
using System.Threading;
using _Project.Scripts.AssetLoader;
using _Project.Scripts.Session;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Builds.Castles
{
    public class CastleUpgradePresenter : IDisposable // TO DO жирный, как уменьшить?
    {
        private readonly CastleUpper _castleUpper;
        private readonly Wallet _wallet;
        private readonly IAssetLoader _assetLoader;
        private readonly CancellationTokenSource _tokenSource;
        private readonly Transform _canvas;

        private UpgradeMenu _upgradeMenu;
        private bool _isLoading;

        public bool IsActive => _upgradeMenu != null && _upgradeMenu.IsActive;

        public CastleUpgradePresenter(CastleUpper castleUpper, Wallet wallet, IAssetLoader assetLoader,
            Transform canvasTransform)
        {
            _tokenSource = new CancellationTokenSource();
            _canvas = canvasTransform;
            _isLoading = false;
            _assetLoader = assetLoader;
            _wallet = wallet;
            _castleUpper = castleUpper;

            SubscribeAll();
        }

        public void Dispose()
        {
            _tokenSource.Clear();
            UnSubscribeAll();

            if (_upgradeMenu != null)
            {
                _upgradeMenu.TriedUpHealth -= UpCastleHealth;
                _upgradeMenu.TriedUpForce -= UpCastleForce;
                _upgradeMenu.TriedUpSpeed -= UpCastleSpeed;
                _assetLoader.ReleaseInstance(_upgradeMenu.gameObject);
            }
        }

        public void TurnOff()
        {
            if (_upgradeMenu != null)
                _upgradeMenu.Hide();
        }

        public void Activate() =>
            ActivateAsync().Forget();

        private void ChangeCostUpgradeHealth(int cost)
        {
            if (_upgradeMenu != null)
                _upgradeMenu.ChangeCostUpgradeHealth(cost);
        }

        private void ChangeCostUpgradeSpeed(int cost)
        {
            if (_upgradeMenu != null)
                _upgradeMenu.ChangeCostUpgradeSpeed(cost);
        }

        private void ChangeCostUpgradeForce(int cost)
        {
            if (_upgradeMenu != null)
                _upgradeMenu.ChangeCostUpgradeForce(cost);
        }

        private async UniTaskVoid ActivateAsync()
        {
            if (_isLoading)
                return;

            if (_upgradeMenu == null)
            {
                CancellationToken token = _tokenSource.Token;
                _isLoading = true;
                UpgradeMenu upgradeMenu = await _assetLoader.InstantiateAsync<UpgradeMenu>("GameUpgradeMenu", _canvas);
                _isLoading = false;

                if (token.IsCancellationRequested)
                {
                    _assetLoader.ReleaseInstance(upgradeMenu.gameObject);
                    return;
                }

                _upgradeMenu = upgradeMenu;
                _upgradeMenu.TriedUpHealth += UpCastleHealth;
                _upgradeMenu.TriedUpForce += UpCastleForce;
                _upgradeMenu.TriedUpSpeed += UpCastleSpeed;
            }

            UpdatePrices();
            _wallet.RefreshInfo();
            _upgradeMenu.Show();
        }

        private void UpdatePrices()
        {
            _upgradeMenu.ChangeCostUpgradeHealth(_castleUpper.GetHealthUpgradeCost());
            _upgradeMenu.ChangeCostUpgradeSpeed(_castleUpper.GetSpeedUpgradeCost());
            _upgradeMenu.ChangeCostUpgradeForce(_castleUpper.GetForceUpgradeCost());
        }

        private void ChangeOpportunitiesBuy(int count)
        {
            if (_upgradeMenu == null)
                return;

            _upgradeMenu.SetCanUpHealth(count >= _castleUpper.GetHealthUpgradeCost());
            _upgradeMenu.SetCanUpSpeed(count >= _castleUpper.GetSpeedUpgradeCost());
            _upgradeMenu.SetCanUpForce(count >= _castleUpper.GetForceUpgradeCost());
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