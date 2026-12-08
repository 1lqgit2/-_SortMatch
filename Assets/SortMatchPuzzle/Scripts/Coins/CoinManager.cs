using System;
using UnityEngine;

namespace SortMatchPuzzle
{
    public static class CoinManager
    {
        public static int PendingCoinAddition
        {
            get => PlayerPrefs.GetInt("PendingCoinAddition", 0);
            set => PlayerPrefs.SetInt("PendingCoinAddition", value);
        }

        public static int GoldCoin
        {
            get => PrefManager.GetInt("GoldCoin", GameManager.Instance.GameSettings.Coins);
            private set
            {
                PrefManager.SetInt("GoldCoin", value);
                UpdateCoin?.Invoke();
            }
        }

        public static bool IsAnimating { get; private set; }
        public static event Action<int> OnStartCoinAnimation;
        public static event Action OnCoinAnimationFinished;
        public static event Action UpdateCoin;

        public static void AddCoinsAnim(int amount, bool animate = false)
        {
            if (animate)
            {
                OnStartCoinAnimation?.Invoke(amount);
                IsAnimating = true;
            }
            else
            {
                GoldCoin += amount;
            }
        }
        public static void ForceFinishAnimation()
        {
            FinishAnimation();
        }
        public static void FinishAnimation()
        {
            if (PendingCoinAddition > 0)
            {
                GoldCoin += PendingCoinAddition;
                PendingCoinAddition = 0;
            }
            IsAnimating = false;
            OnCoinAnimationFinished?.Invoke();
        }
        public static void OnCoinReach()
        {
            if (PendingCoinAddition > 0)
                PendingCoinAddition--;

            GoldCoin++;
        }
        public static bool IsEnoughCoin(int payCoin)
        {
            return GoldCoin >= payCoin;
        }
        public static void AddPendingCoins(int amount)
        {
            PendingCoinAddition += amount;
        }
        public static void AddCoins(int amount)
        {
            GoldCoin += amount;
        }

        public static void SubtractCoins(int amount)
        {
            GoldCoin -= amount;
        }
    }

}