using System;
using UnityEngine;

public class MatchRewardController : MonoBehaviour
{
    public static MatchRewardController Instance { get; private set; }

    [Header("Default Coin Rewards")]
    [SerializeField] private int winCoins = 50;
    [SerializeField] private int lossOrCompletionCoins = 15;
    [SerializeField] private int queenBonusCoins = 20;

    private bool rewardClaimedForCurrentMatch;

    // Fires when coins are awarded: (totalCoinsAwarded, reasonSummary)
    public event Action<int, string> OnMatchRewardGranted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Call this when a new match starts so rewards can be earned once for that match
    public void BeginNewMatch()
    {
        rewardClaimedForCurrentMatch = false;
    }

    // Call this from GameManager when the match ends
    public int GrantMatchEndReward(bool playerWon, bool pocketedQueen = false)
    {
        if (rewardClaimedForCurrentMatch)
        {
            return 0;
        }

        rewardClaimedForCurrentMatch = true;

        int totalReward = playerWon ? winCoins : lossOrCompletionCoins;
        if (pocketedQueen)
        {
            totalReward += queenBonusCoins;
        }

        if (totalReward > 0 && CoinManager.Instance != null)
        {
            CoinManager.Instance.AddCoins(totalReward);
        }

        string reason = playerWon ? "Match Win" : "Match Completed";
        if (pocketedQueen)
        {
            reason += " + Queen Bonus";
        }

        OnMatchRewardGranted?.Invoke(totalReward, reason);
        return totalReward;
    }

    // Optional hook if you also want small per-round or streak bonuses
    public void GrantBonusCoins(int amount, string reason = "Bonus")
    {
        if (amount <= 0) return;

        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.AddCoins(amount);
        }

        OnMatchRewardGranted?.Invoke(amount, reason);
    }
}
