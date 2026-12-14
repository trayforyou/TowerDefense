using System;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.Enemies;
using _Project.Scripts.UI.Presenters;
using _Project.Scripts.UI.Views;
using UnityEngine;

namespace _Project.Scripts.Session
{
    public class SessionHandler : IDisposable
    {
        private readonly Castle _castle;
        private readonly FiringSwitch _firingSwitch;
        private readonly SpawnerCurator _spawnerCurator;
        private readonly CastleUpgradePresenter _castleUpgradePresenter;
        private readonly BuildMenuPresenter _buildMenuPresenter;
        private readonly SessionView _sessionView;
        private readonly MetaMoneyBank _bank;
        private readonly EndMenuPresenter _endMenu;
        private readonly Wallet _wallet;
        private readonly ContinueOfferPresenter _continueOfferPresenter;

        private bool _isReviveUsed;
        
        public event Action<int> GameEnded;

        public SessionHandler(Wallet wallet, Castle castle, FiringSwitch firingSwitch, SpawnerCurator spawnerCurator,
            CastleUpgradePresenter castleUpgradePresenter, BuildMenuPresenter buildMenuPresenter, SessionView sessionView, MetaMoneyBank bank,
            EndMenuPresenter endMenu, ContinueOfferPresenter continueOfferPresenter)
        {
            _isReviveUsed = false;
            _continueOfferPresenter = continueOfferPresenter;
            _wallet = wallet;
            _endMenu = endMenu;
            _castle = castle;
            _firingSwitch = firingSwitch;
            _spawnerCurator = spawnerCurator;
            _castleUpgradePresenter = castleUpgradePresenter;
            _buildMenuPresenter = buildMenuPresenter;
            _sessionView = sessionView;
            _bank = bank;

            SubscribeAll();
        }

        public void Start()
        {
            _sessionView.Show();
            _spawnerCurator.StartWave();
            _wallet.RefreshInfo();
        }

        public void Dispose()
        {
            Time.timeScale = 1f;
            UnSubscribeAll();
        }

        private void End()
        {
            if (!_isReviveUsed)
            {
                Time.timeScale = 0f;
                _isReviveUsed = true;
                UiHide();
                _continueOfferPresenter.Show();
                return;
            }
            
            _castle.Died -= End;
            _firingSwitch.TurnOff();
            _spawnerCurator.Stop();
            UiHide();
            _sessionView.Hide();

            int reward = _bank.CalculateMoney(_spawnerCurator.WaveNumber, _spawnerCurator.EnemiesDeaths);

            GameEnded?.Invoke(reward);

            _endMenu.Show(_spawnerCurator.WaveNumber, _spawnerCurator.EnemiesDeaths, reward);
        }

        private void UiHide()
        {
            _castleUpgradePresenter.TurnOff();
            _buildMenuPresenter.TurnOff();
        }
        
        private void MadeDecision(bool decision)
        {
            if (decision)
                _castle.Revive();
            else
                End();

            Time.timeScale = 1f;
        }

        private void SubscribeAll()
        {
            _continueOfferPresenter.OnMadeDecision += MadeDecision;
            _castle.Died += End;
            _spawnerCurator.WaveNumberChanged += _sessionView.ChangeWaveNumber;
            _spawnerCurator.TimeChanged += _sessionView.ChangeWaveTime;
            _spawnerCurator.ChangedEnemiesCount += _sessionView.ChangeEnemiesCount;
            _spawnerCurator.InitializedEnemiesCount += _sessionView.InitializeEnemiesCount;
            _castle.ValueChanged += _sessionView.ChangeHealthInfo;
            _wallet.ValueChanged += _sessionView.ChangeCountMoney;
        }

        private void UnSubscribeAll()
        {
            _continueOfferPresenter.OnMadeDecision -= MadeDecision;
            _castle.Died -= End;
            _spawnerCurator.WaveNumberChanged -= _sessionView.ChangeWaveNumber;
            _spawnerCurator.TimeChanged -= _sessionView.ChangeWaveTime;
            _spawnerCurator.ChangedEnemiesCount -= _sessionView.ChangeEnemiesCount;
            _spawnerCurator.InitializedEnemiesCount -= _sessionView.InitializeEnemiesCount;
            _castle.ValueChanged -= _sessionView.ChangeHealthInfo;
            _wallet.ValueChanged -= _sessionView.ChangeCountMoney;
        }
    }
}