using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace _Project.Scripts.Savers
{
    [Serializable]
    public class SaveDataLevels : ISaveData
    {
        [JsonRequired]
        private Dictionary<MetaUpgradeType, int> _levels;

        [JsonConstructor]
        public SaveDataLevels()
        {
            _levels = new();

            foreach (MetaUpgradeType type in Enum.GetValues(typeof(MetaUpgradeType)))
                _levels[type] = 0;
        }

        public int GetLevel(MetaUpgradeType upgradeType) => 
            _levels.GetValueOrDefault(upgradeType, 0);

        public SaveDataLevels(Dictionary<MetaUpgradeType, int> levels) =>
            _levels = new Dictionary<MetaUpgradeType, int>(levels);
    }
}