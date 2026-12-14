namespace _Project.Scripts
{
    public class SessionCounter
    {
        private int _sessionNumber = 0;

        public bool IsEven => _sessionNumber % 2 == 0;

        public void Next() => 
            _sessionNumber++;
    }
}