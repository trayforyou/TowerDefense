using _Project.Scripts.ScriptableObjects;

namespace _Project.Scripts.Builds.Shooters
{
    public class GunFactory
    {
        private readonly ShooterConfig _shooterConfig;
        private readonly Bullet _bullet;

        public GunFactory(Bullet bullet, ShooterConfig shooterConfig)
        {
            _bullet = bullet;
            _shooterConfig = shooterConfig;
        }

        public Gun CreateGun(GunParameters parameters)
        {
            return new Gun(
                new Shooter(_shooterConfig, parameters.Damage, parameters.ShootDelay,
                    _bullet, parameters.MainMultiplierDamage, parameters.MainMultiplierDelay),
                new EnemyFinder(parameters.Radius, _shooterConfig, parameters.CenterFindPosition));
        }
    }
}