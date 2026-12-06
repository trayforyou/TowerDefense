using System;

namespace _Project.Scripts.MainMenuScene
{
    public class MainMenuPresenter : IDisposable
    {
        private readonly MainMenu _mainMenu;
        private readonly MetaMoneyBank _metaMoneyBank;

        public event Action OnLoadGame;

        public MainMenuPresenter(MainMenu menu, MetaMoneyBank metaMoneyBank)
        {
            _metaMoneyBank = metaMoneyBank;
            _mainMenu = menu;
            _mainMenu.Initialize();
            ChangeValue(_metaMoneyBank.GetBalance());
            SubscribeAll();
        }
        
        public void Dispose()
        {
            _metaMoneyBank.OnValueChanged -= ChangeValue;
            _mainMenu.TriedLoadGame -= LoadGame;
        }
        
        private void SubscribeAll()
        {
            _mainMenu.TriedLoadGame += LoadGame;
            _metaMoneyBank.OnValueChanged += ChangeValue;
        }

        private void ChangeValue(int newValue) =>
            _mainMenu.ChangeValue(newValue.ToString());

        private void LoadGame() =>
            OnLoadGame?.Invoke();
    }
}