using Cysharp.Threading.Tasks;

namespace _Project.Scripts.Ads
{
    public interface IAdsService
    {
        public UniTask InitializeAsync();
        public UniTask<bool> ShowRewardedAsync();
        public UniTask ShowInterstitialAsync();
    }
}