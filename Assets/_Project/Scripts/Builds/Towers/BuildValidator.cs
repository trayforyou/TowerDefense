using System.Collections.Generic;
using _Project.Scripts.Analytics;
using _Project.Scripts.Builds.Castles;
using _Project.Scripts.ScriptableObjects;
using UnityEngine;

namespace _Project.Scripts.Builds.Towers
{
    public class BuildValidator
    {
        private readonly Castle _castle;
        private readonly float _minDistanceForBuilding;

        private HashSet<Tower> _towers = new();
        private readonly GameInfoCollector _gameInfoCollector;

        public BuildValidator(Castle castle, BuildConfig buildConfig, GameInfoCollector gameInfoCollector)
        {
            _gameInfoCollector = gameInfoCollector;
            _minDistanceForBuilding = buildConfig.MinDistanceForBuilding;
            _castle = castle;
        }

        public void AddTower(Tower tower)
        {
            _towers.Add(tower);
            _gameInfoCollector.ChangeTowersCount(_towers.Count);
        }

        public bool TryValidateBuildPoint(Vector3 buildPosition)
        {
            float distance = Vector3.Distance(buildPosition, _castle.transform.position);

            if (distance < _minDistanceForBuilding)
                return false;

            foreach (Tower tower in _towers)
            {
                distance = Vector3.Distance(tower.transform.position, buildPosition);

                if (distance < _minDistanceForBuilding)
                    return false;
            }

            return true;
        }
    }
}