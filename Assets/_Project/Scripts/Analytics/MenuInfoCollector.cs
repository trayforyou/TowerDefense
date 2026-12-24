namespace _Project.Scripts.Analytics
{
    public class MenuInfoCollector
    {
        private readonly IMenuInfoDispatcher _menuInfoDispatcher;

        public MenuInfoCollector(IMenuInfoDispatcher menuInfoDispatcher) => 
            _menuInfoDispatcher = menuInfoDispatcher;

        public void StartGame(int metaCurrency) => 
            _menuInfoDispatcher.SendInfoStartGame(metaCurrency);
    }
}