using UnityEngine;

namespace _Project.Scripts.Analytics
{
    public class GameInfoCollector
    {
        private const string NotEnoughCoins = "not_enough_coins";
        private const string TooCloseToTower = "too_close_to_tower";

        private readonly IGameInfoDispatcher _dispatcher;
        private readonly MetaMoneyBank _metaMoneyBank;

        private int _currentTowersCount;
        private int _wavesSurvived;
        private int _currentMoney;

        public GameInfoCollector(IGameInfoDispatcher infoDispatcher, MetaMoneyBank metaMoneyBank)
        {
            _wavesSurvived = 0;
            _currentTowersCount = 0;
            _currentMoney = 0;
            _metaMoneyBank = metaMoneyBank;
            _dispatcher = infoDispatcher;
        }

        public void WaveStart(int enemiesCount) => 
            _dispatcher.SendInfoWaveStarted(_wavesSurvived, enemiesCount);

        public void WaveComplete() => 
            _dispatcher.SendInfoWaveCompleted(_wavesSurvived, _currentTowersCount, _currentMoney);

        public void TowerBuildMenu(int cost) =>
            _dispatcher.SendInfoTowerBuilt(_wavesSurvived, cost, _currentMoney,
                _currentTowersCount);

        public void RejectTooClose() => 
            BuildReject(TooCloseToTower);

        public void RejectNoMoney() => 
            BuildReject(NotEnoughCoins);

        public void EndGame(int metaCurrency, int enemiesDeaths) =>
            _dispatcher.SendInfoGameOver(_wavesSurvived, enemiesDeaths, _currentTowersCount, metaCurrency);

        public void DamageCastle(int currentHealth) =>
            _dispatcher.SendInfoCastleDamaged(_wavesSurvived, currentHealth);

        public void ReturnedToMenu() =>
            _dispatcher.SendInfoReturnedToMenu(_wavesSurvived, _metaMoneyBank.GetBalance());

        public void RestartSession() =>
            _dispatcher.SendInfoWavesSurvived(_wavesSurvived);

        public void ChangeTowersCount(int towers) =>
            _currentTowersCount = towers;

        public void ChangeWaveNumber(int number) =>
            _wavesSurvived = number;

        public void ChangeMoney(int money) =>
            _currentMoney = money;

        private void BuildReject(string reason) =>
            _dispatcher.SendInfoBuildRejected(reason, _wavesSurvived);
    }
}