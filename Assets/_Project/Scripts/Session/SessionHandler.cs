using System;
using _Project.Scripts.Analytics;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.Enemies;
using _Project.Scripts.UI.Presenters;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Session
{
    public class SessionHandler : IDisposable
    {
        private readonly SpawnerCurator _spawnerCurator;
        private readonly FiringSwitch _firingSwitch;
        private readonly MetaMoneyBank _bank;
        private readonly Castle _castle;
        private readonly Wallet _wallet;
        private readonly CastleUpgradePresenter _castleUpgradePresenter;
        private readonly ContinueOfferPresenter _continueOfferPresenter;
        private readonly BuildMenuPresenter _buildMenuPresenter;
        private readonly SessionPresenter _sessionPresenter;
        private readonly EndMenuPresenter _endMenuPresenter;
        private readonly GameInfoCollector _gameInfoCollector;

        private bool _isReviveUsed;

        public SessionHandler(Wallet wallet, Castle castle, FiringSwitch firingSwitch, SpawnerCurator spawnerCurator,
            CastleUpgradePresenter castleUpgradePresenter, BuildMenuPresenter buildMenuPresenter, MetaMoneyBank bank,
            EndMenuPresenter endMenuPresenter, ContinueOfferPresenter continueOfferPresenter,
            SessionPresenter sessionPresenter, GameInfoCollector gameInfoCollector)
        {
            _isReviveUsed = false;
            _gameInfoCollector = gameInfoCollector;
            _spawnerCurator = spawnerCurator;
            _firingSwitch = firingSwitch;
            _wallet = wallet;
            _castle = castle;
            _bank = bank;
            _castleUpgradePresenter = castleUpgradePresenter;
            _continueOfferPresenter = continueOfferPresenter;
            _buildMenuPresenter = buildMenuPresenter;
            _sessionPresenter = sessionPresenter;
            _endMenuPresenter = endMenuPresenter;

            SubscribeAll();
        }

        public void Start()
        {
            _sessionPresenter.Show();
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
            _sessionPresenter.Hide();

            int reward = _bank.CalculateMoney(_spawnerCurator.WaveNumber, _spawnerCurator.EnemiesDeaths);
            _gameInfoCollector.EndGame(reward, _spawnerCurator.EnemiesDeaths);

            _endMenuPresenter.Show(_spawnerCurator.WaveNumber, _spawnerCurator.EnemiesDeaths, reward);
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
        }

        private void UnSubscribeAll()
        {
            _continueOfferPresenter.OnMadeDecision -= MadeDecision;
            _castle.Died -= End;
        }
    }
}