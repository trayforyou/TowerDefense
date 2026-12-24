using System;
using _Project.Scripts.Analytics;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.ScriptableObjects;
using UnityEngine;
using Zenject;

namespace _Project.Scripts.Builds.Castles
{
    [RequireComponent(typeof(ParticleSystem))]
    public class Castle : MonoBehaviour
    {
        [SerializeField] private Transform _shootPoint;

        private GameInfoCollector _gameInfoCollector;
        private ParticleSystem _particles;
        private CastleHealth _health;
        private Gun _gun;

        public event HealthChangedEventHandler ValueChanged;
        public event Action Died;

        public int CurrentHealth => _health.Points;

        [ContextMenu("Die")]
        public void DieFromInspector() => 
            _health.TakeDamage(int.MaxValue);

        private void Awake() =>
            _particles = GetComponent<ParticleSystem>();

        private void OnDestroy()
        {
            _gun.Dispose();
            _health.ValueChanged -= OnHealthValueChange;
            _health.Died -= Die;
        }

        [Inject]
        public void Construct(GameInfoCollector gameInfoCollector) => 
            _gameInfoCollector = gameInfoCollector;

        public void TakeDamage(int damage)
        {
            if (_health == null)
                throw new Exception("_health не инициализирован");

            _particles.Play();
            _health.TakeDamage(damage);

            _gameInfoCollector.DamageCastle(CurrentHealth);
        }

        public void SetConfig(CastleConfig config, Gun gun,float healthMultiplier)
        {
            _gun = gun;
            _gun.SetShootPoint(_shootPoint.position);

            CreateHealth(config, healthMultiplier);
            ValueChanged?.Invoke(_health.MaxPoints, _health.MaxPoints);
            
            _gun.FindAndShoot();
        }

        public void UpHealth() => 
            _health.TryUpgrade();

        public void UpForce(int damage) =>
            _gun.SetDamage(damage);

        public void UpSpeed(float delay) =>
            _gun.SetShootDelay(delay);

        public void Revive()
        {
            _health.RestoreHealth();
            _gun.FindAndShoot();
        }
        
        private void Die()
        {
            _gun.Stop();
            Died?.Invoke();
        }

        private void OnHealthValueChange(int points, int maxPoints) =>
            ValueChanged?.Invoke(points, maxPoints);

        private void CreateHealth(CastleConfig config, float healthMultiplier)
        {
            _health = new CastleHealth((int)(config.StartHealthCastle * healthMultiplier), config.UpgradeMultiplier);
            _health.ValueChanged += OnHealthValueChange;
            _health.Died += Die;
            _health.RefreshInfo();
        }
    }
}