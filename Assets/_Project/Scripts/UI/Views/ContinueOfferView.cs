using System;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.UI.Views
{
    public class ContinueOfferView : GameInteractableMenu
    {
        [SerializeField] private Button _watchAd;
        [SerializeField] private Button _decline;
        
        public event Action OnWatchAdClicked;
        public event Action OnDecline;
        
        protected override void Awake()
        {
            base.Awake();
            _watchAd.onClick.AddListener(WatchAd);
            _decline.onClick.AddListener(Exit);
        }

        private void OnDestroy()
        {
            _watchAd.onClick.RemoveListener(WatchAd);
            _decline.onClick.RemoveListener(Exit);
        }
        
        private void Exit()
        {
            SetButtonsInteractable(false);
            OnDecline?.Invoke();
        }

        private void WatchAd()
        {
            SetButtonsInteractable(false);
            OnWatchAdClicked?.Invoke();
        }
        
        private void SetButtonsInteractable(bool value)
        {
            _watchAd.interactable = value;
            _decline.interactable = value;
        }
    }
}