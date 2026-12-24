using System;
using _Project.Scripts.Analytics;

namespace _Project.Scripts.Session
{
    public class Wallet
    {
        private readonly GameInfoCollector _gameInfoCollector;
        public event Action<int> ValueChanged;

        public int Count { get; private set; }

        public Wallet(GameInfoCollector gameInfoCollector) => 
            _gameInfoCollector = gameInfoCollector;

        public void RefreshInfo()
        {
            _gameInfoCollector.ChangeMoney(Count);
            ValueChanged?.Invoke(Count);
        }

        public void AddMoney(int count)
        {
            Count += count;
            RefreshInfo();
        }

        public bool TryTakeMoney(int count)
        {
            if (Count < count)
                return false;

            Count -= count;
            RefreshInfo();

            return true;
        }
    }
}