using System;
using _Project.Scripts.UI.Views;

namespace _Project.Scripts.UI.Presenters
{
    public class MainMenuPresenter : IDisposable
    {
        private readonly MainMenuView _mainMenuView;
        private readonly MetaMoneyBank _metaMoneyBank;

        public event Action OnLoadGame;

        public MainMenuPresenter(MainMenuView menuView, MetaMoneyBank metaMoneyBank)
        {
            _metaMoneyBank = metaMoneyBank;
            _mainMenuView = menuView;
            _mainMenuView.Initialize();
            ChangeValue(_metaMoneyBank.GetBalance());
            SubscribeAll();
        }
        
        public void Dispose()
        {
            _metaMoneyBank.OnValueChanged -= ChangeValue;
            _mainMenuView.TriedLoadGame -= LoadGame;
        }
        
        private void SubscribeAll()
        {
            _mainMenuView.TriedLoadGame += LoadGame;
            _metaMoneyBank.OnValueChanged += ChangeValue;
        }

        private void ChangeValue(int newValue) =>
            _mainMenuView.ChangeValue(newValue.ToString());

        private void LoadGame() =>
            OnLoadGame?.Invoke();
    }
}