namespace _Project.Scripts.Builds.Castles
{
    public delegate void HealthChangedEventHandler(int currentHealth, int maxHealth);

    public class CastleHealth : Health
    {
        private readonly float _healthMultiply;

        public event HealthChangedEventHandler ValueChanged;

        public CastleHealth(int points, float healthPercentMultiply) : base(points) =>
            _healthMultiply = healthPercentMultiply;

        public void RefreshInfo() =>
            ValueChange();

        public void RestoreHealth()
        {
            Points = MaxPoints;
            ValueChange();
        }
        
        public void TryUpgrade()
        {
            MaxPoints = (int)(MaxPoints * _healthMultiply);
            int tempHp = (int)(Points * _healthMultiply);

            if (Points == tempHp)
                Points++;
            else
                Points = tempHp;

            ValueChange();
        }

        protected override void ValueChange() =>
            ValueChanged?.Invoke(Points, MaxPoints);
    }
}