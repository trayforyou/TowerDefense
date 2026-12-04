using System;
using System.Threading;
using _Project.Scripts.ScriptableObjects;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

namespace _Project.Scripts.Enemies
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Mover : MonoBehaviour
    {
        private NavMeshAgent _agent;
        private EnemiesConfig _config;
        private Transform _target;
        private CancellationTokenSource _tokenSource;

        public event Action HasCome;
        public event Action Running;

        private void Awake() => 
            _agent = GetComponent<NavMeshAgent>(); // TO DO Если в конструктор добавить NavMeshAgent, то можно будет убрать монобех.

        private void OnDestroy() => 
            Stop();

        public void Stop()
        {
            _tokenSource.Clear();

            if (_agent.isActiveAndEnabled)
                _agent.isStopped = true;
        }

        public void SetParams(Transform target, EnemiesConfig config)
        {
            _target = target;
            _config = config;

            _agent.stoppingDistance = _config.EnemyStopDistance;
            _agent.speed = _config.EnemySpeed;
        }

        public void GoToTarget()
        {
            if (!_agent.isOnNavMesh)
            {
                float maxDistance = 2.0f;

                if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, maxDistance, NavMesh.AllAreas))
                    _agent.Warp(hit.position);
                else
                    throw new Exception("Агент не на навмеше");
            }

            _tokenSource.Clear();

            _agent.destination = _target.position;

            _tokenSource = new CancellationTokenSource();
            RunToTower(_tokenSource.Token).Forget();
        }

        private async UniTaskVoid RunToTower(CancellationToken token) // TO DO Проверить на корректную работу
        {
            try
            {
                _agent.isStopped = false;

                Running?.Invoke();

                await UniTask.NextFrame(token);

                while (_agent.remainingDistance > _agent.stoppingDistance)
                    await UniTask.NextFrame(token);

                _agent.isStopped = true;
                _agent.velocity = Vector3.zero;
                HasCome?.Invoke();
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}