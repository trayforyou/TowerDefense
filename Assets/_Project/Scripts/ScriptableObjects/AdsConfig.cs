using UnityEngine;

namespace _Project.Scripts.ScriptableObjects
{
    [CreateAssetMenu(fileName = "AdsConfig", menuName = "Scriptable Objects/AdsConfig")]
    public class AdsConfig : ScriptableObject
    {
        [field: SerializeField] public string AndroidGameId { get; private set; } = "800530042";
        [field: SerializeField] public string RewardedAdUnitId { get; private set; } = "BP_Rewarded_Android";
        [field: SerializeField] public string InterstitialAdUnitId { get; private set; } = "BP_Interstitial_Android";
        [field: SerializeField] public bool TestMode { get; private set; } = true;
    }
}