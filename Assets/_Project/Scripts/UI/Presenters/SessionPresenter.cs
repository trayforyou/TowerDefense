using System;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.Enemies;
using _Project.Scripts.Session;
using _Project.Scripts.UI.Views;

namespace _Project.Scripts.UI.Presenters
{
    public class SessionPresenter : IDisposable
    {
        private readonly SpawnerCurator _spawnerCurator;
        private readonly SessionView _sessionView;
        private readonly Castle _castle;
        private readonly Wallet _wallet;

        public SessionPresenter(SpawnerCurator spawnerCurator,SessionView sessionView, Castle castle, Wallet wallet)
        {
            _castle = castle;
            _sessionView = sessionView;
            _spawnerCurator = spawnerCurator;
            _wallet = wallet;

            SubscribeAll();
        }

        public void Dispose() => 
            UnsubscribeAll();
        
        public void Show() => 
            _sessionView.Show();

        public void Hide() => 
            _sessionView.Hide();

        private void SubscribeAll()
        {
            _spawnerCurator.WaveNumberChanged += _sessionView.ChangeWaveNumber;
            _spawnerCurator.TimeChanged += _sessionView.ChangeWaveTime;
            _spawnerCurator.ChangedEnemiesCount += _sessionView.ChangeEnemiesCount;
            _spawnerCurator.InitializedEnemiesCount += _sessionView.InitializeEnemiesCount;
            _castle.ValueChanged += _sessionView.ChangeHealthInfo;
            _wallet.ValueChanged += _sessionView.ChangeCountMoney;
        }

        private void UnsubscribeAll()
        {
            _spawnerCurator.WaveNumberChanged -= _sessionView.ChangeWaveNumber;
            _spawnerCurator.TimeChanged -= _sessionView.ChangeWaveTime;
            _spawnerCurator.ChangedEnemiesCount -= _sessionView.ChangeEnemiesCount;
            _spawnerCurator.InitializedEnemiesCount -= _sessionView.InitializeEnemiesCount;
            _castle.ValueChanged -= _sessionView.ChangeHealthInfo;
            _wallet.ValueChanged -= _sessionView.ChangeCountMoney;
        }
    }
}