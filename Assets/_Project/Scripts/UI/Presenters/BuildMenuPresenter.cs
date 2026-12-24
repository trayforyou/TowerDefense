using System;
using System.Threading;
using _Project.Scripts.Analytics;
using _Project.Scripts.AssetLoader.AddressablesLoader;
using _Project.Scripts.Builds.Towers;
using _Project.Scripts.Session;
using _Project.Scripts.UI.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.UI.Presenters
{
    public class BuildMenuPresenter : IDisposable
    {
        private readonly BuildValidator _validator;
        private readonly TowerBuilder _strongTowerBuilder;
        private readonly TowerBuilder _fastTowerBuilder;
        private readonly Wallet _wallet;
        private readonly CancellationTokenSource _tokenSource;
        private readonly AsyncViewContainer<BuildInteractableMenuView> _viewContainer;
        private readonly GameInfoCollector _gameInfoCollector;
        private readonly string _viewKey;
        
        private Vector3 _buildPosition;

        public bool IsActive => _viewContainer.View != null && _viewContainer.View.IsActive;

        public BuildMenuPresenter(Wallet wallet, BuildValidator validator,
            AsyncViewContainer<BuildInteractableMenuView> viewContainer, TowerBuilder strongBuilder,
            TowerBuilder fastBuilder, AddressableKeysContainer keysContainer,GameInfoCollector gameInfoCollector)
        {
            _gameInfoCollector = gameInfoCollector;
            _tokenSource = new CancellationTokenSource();
            _viewKey = keysContainer.BuildMenu;
            _viewContainer = viewContainer;
            _fastTowerBuilder = fastBuilder;
            _strongTowerBuilder = strongBuilder;
            _validator = validator;
            _wallet = wallet;

            SubscribeAll();
        }

        public void TurnOff()
        {
            if (_viewContainer.View != null)
                _viewContainer.View.Hide();
        }

        public void Activate(Vector3 buildPosition)
        {
            if (_validator.TryValidateBuildPoint(buildPosition))
                ActivateAsync(buildPosition).Forget();
            else
                _gameInfoCollector.RejectTooClose();
        }

        private async UniTaskVoid ActivateAsync(Vector3 buildPosition)
        {
            if (_viewContainer.View == null)
            {
                if (await _viewContainer.TryInitializeInteractiveView(_viewKey, _tokenSource.Token) == false)
                    return;

                _viewContainer.View.TriedBuyStrongTower += BuildStrongTower;
                _viewContainer.View.TriedBuyFastTower += BuildFastTower;
                _viewContainer.View.SetCostTowers(_fastTowerBuilder.Cost, _strongTowerBuilder.Cost);
            }

            _buildPosition = buildPosition;
            ChangeOpportunitiesBuy(_wallet.Count);
            _viewContainer.View.Show();
        }

        private void SubscribeAll()
        {
            _wallet.ValueChanged += ChangeOpportunitiesBuy;
            _fastTowerBuilder.Built += ProcessTower;
            _strongTowerBuilder.Built += ProcessTower;
        }

        private void UnSubscribeAll()
        {
            _wallet.ValueChanged -= ChangeOpportunitiesBuy;
            _fastTowerBuilder.Built -= ProcessTower;
            _strongTowerBuilder.Built -= ProcessTower;
        }

        private void ProcessTower(Tower tower, int cost)
        {
            if (_viewContainer.View == null)
                return;

            if (tower != null)
                _validator.AddTower(tower);
            
            _gameInfoCollector.TowerBuildMenu(cost);

            _viewContainer.View.Hide();
        }

        private void BuildFastTower()
        {
            if (_fastTowerBuilder.Build(_buildPosition) == false)
                _gameInfoCollector.RejectNoMoney();
        }

        private void BuildStrongTower()
        {
            if (_strongTowerBuilder.Build(_buildPosition) == false)
                _gameInfoCollector.RejectNoMoney();
        }

        private void ChangeOpportunitiesBuy(int count)
        {
            if (_viewContainer.View == null)
                return;

            _viewContainer.View.SetCanBuyFastTower(count >= _fastTowerBuilder.Cost);
            _viewContainer.View.SetCanBuyStrongTower(count >= _strongTowerBuilder.Cost);
        }

        public void Dispose()
        {
            _tokenSource?.Clear();

            if (_viewContainer.View != null)
            {
                _viewContainer.View.TriedBuyFastTower -= BuildFastTower;
                _viewContainer.View.TriedBuyStrongTower -= BuildStrongTower;
            }

            _viewContainer.Dispose();
            UnSubscribeAll();
        }
    }
}