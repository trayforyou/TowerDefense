using System;
using _Project.Scripts.Builds.Shooters;
using _Project.Scripts.ScriptableObjects;
using UnityEngine;

namespace _Project.Scripts.Builds.Castles
{
    [RequireComponent(typeof(ParticleSystem))]
    public class Castle : MonoBehaviour
    {
        [SerializeField] private Transform _shootPoint;

        private ParticleSystem _particles;
        private CastleHealth _health;
        private Gun _gun;

        public event HealthChangedEventHandler ValueChanged;
        public event Action Damaged;
        public event Action Died;

        public int CurrentHealth => _health.Points;

        [ContextMenu("Die")]
        public void DieFromInspector()
        {
            _health.TakeDamage(int.MaxValue);
        }

        private void Awake() =>
            _particles = GetComponent<ParticleSystem>();

        private void OnDestroy()
        {
            _gun.Dispose();
            _health.ValueChanged -= ChangedHealthValue;
            _health.Died -= Die;
        }

        public void TakeDamage(int damage)
        {
            if (_health == null)
                throw new Exception("_health не инициализирован");

            _particles.Play();
            _health.TakeDamage(damage);
            
            Damaged?.Invoke();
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

        private void ChangedHealthValue(int points, int maxPoints) =>
            ValueChanged?.Invoke(points, maxPoints);

        private void CreateHealth(CastleConfig config, float healthMultiplier)
        {
            _health = new CastleHealth((int)(config.StartHealthCastle * healthMultiplier), config.UpgradeMultiplier);
            _health.ValueChanged += ChangedHealthValue;
            _health.Died += Die;
            _health.RefreshInfo();
        }
    }
}