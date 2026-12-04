using System;
using System.Collections;
using System.Threading;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.ScriptableObjects;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Enemies
{
    public class EnemyAttacker : MonoBehaviour // TO DO можно убрать монобех
    {
        private EnemiesConfig _config;
        private Castle _castle;
        private float _sqrStopDistance;
        private Transform _transform;
        private CancellationTokenSource _tokenSource;
        private TimeSpan _wait;

        public event Action Attacking;
        public event Action NeedingRun;

        private void OnDestroy() =>
            Stop();

        public void Initialize(EnemiesConfig config, Castle castle, float sqrStopDistance, Transform enemy)
        {
            _config = config;
            _castle = castle;
            _sqrStopDistance = sqrStopDistance;
            _transform = enemy;
            _wait = TimeSpan.FromSeconds(_config.EnemyAttackDelay);
        }

        public void Attack()
        {
            Stop();

            _tokenSource = new CancellationTokenSource();
            StartAttackProcess(_tokenSource.Token).Forget();
        }

        public void Stop() =>
            _tokenSource.Clear();

        private async UniTaskVoid StartAttackProcess(CancellationToken token)
        {
            try
            {
                float sqrDistance = Vector3.SqrMagnitude(_castle.transform.position - _transform.position);

                while (sqrDistance < _sqrStopDistance)
                {
                    _castle.TakeDamage(_config.EnemyDamage);
                    Attacking?.Invoke();
                    sqrDistance = Vector3.SqrMagnitude(_castle.transform.position - _transform.position);

                    await UniTask.Delay(_wait, cancellationToken: token);
                }

                NeedingRun?.Invoke();
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}