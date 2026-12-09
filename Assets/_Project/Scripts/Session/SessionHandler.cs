using System;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.Builds.Towers;
using _Project.Scripts.Enemies;
using _Project.Scripts.UI.Presenters;
using _Project.Scripts.UI.Views;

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

        public event Action<int> GameEnded;

        public SessionHandler(Wallet wallet, Castle castle, FiringSwitch firingSwitch, SpawnerCurator spawnerCurator,
            CastleUpgradePresenter castleUpgradePresenter, BuildMenuPresenter buildMenuPresenter, SessionView sessionView, MetaMoneyBank bank,
            EndMenuPresenter endMenu)
        {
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

        public void Dispose() =>
            UnSubscribeAll();

        private void End()
        {
            _castle.Died -= End;
            _firingSwitch.TurnOff();
            _spawnerCurator.Stop();
            _castleUpgradePresenter.TurnOff();
            _buildMenuPresenter.TurnOff();
            _sessionView.Hide();

            int reward = _bank.CalculateMoney(_spawnerCurator.WaveNumber, _spawnerCurator.EnemiesDeaths);

            GameEnded?.Invoke(reward);

            _endMenu.Show(_spawnerCurator.WaveNumber, _spawnerCurator.EnemiesDeaths, reward);
        }

        private void SubscribeAll()
        {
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