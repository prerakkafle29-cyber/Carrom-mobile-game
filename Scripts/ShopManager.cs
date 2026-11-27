using System;
using System.Collections.Generic;
using UnityEngine;

public enum CosmeticCategory
{
    Striker,
    BoardTheme,
    Emoji
}

[Serializable]
public class CosmeticItem
{
    public string id;
    public string displayName;
    public CosmeticCategory category;
    public int coinCost;
    public bool unlockedByDefault;
}

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [SerializeField] private List<CosmeticItem> items = new List<CosmeticItem>();

    public event Action OnShopUpdated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        InitializeDefaults();
    }

    private void InitializeDefaults()
    {
        foreach (var item in items)
        {
            string unlockKey = GetUnlockKey(item.id);
            if (!PlayerPrefs.HasKey(unlockKey))
            {
                PlayerPrefs.SetInt(unlockKey, item.unlockedByDefault ? 1 : 0);
            }

            string equippedKey = GetEquippedKey(item.category);
            if (!PlayerPrefs.HasKey(equippedKey) && item.unlockedByDefault)
            {
                PlayerPrefs.SetString(equippedKey, item.id);
            }
        }
        PlayerPrefs.Save();
    }

    public bool IsUnlocked(string itemId)
    {
        return PlayerPrefs.GetInt(GetUnlockKey(itemId), 0) == 1;
    }

    public string GetEquippedId(CosmeticCategory category)
    {
        return PlayerPrefs.GetString(GetEquippedKey(category), "");
    }

    public bool BuyOrEquip(string itemId)
    {
        CosmeticItem item = items.Find(i => i.id == itemId);
        if (item == null) return false;

        if (IsUnlocked(item.id))
        {
            PlayerPrefs.SetString(GetEquippedKey(item.category), item.id);
            PlayerPrefs.Save();
            OnShopUpdated?.Invoke();
            return true;
        }

        if (CoinManager.Instance == null || !CoinManager.Instance.TrySpendCoins(item.coinCost))
        {
            return false;
        }

        PlayerPrefs.SetInt(GetUnlockKey(item.id), 1);
        PlayerPrefs.SetString(GetEquippedKey(item.category), item.id);
        PlayerPrefs.Save();
        OnShopUpdated?.Invoke();
        return true;
    }

    private string GetUnlockKey(string itemId) => $"Unlocked_{itemId}";
    private string GetEquippedKey(CosmeticCategory category) => $"Equipped_{category}";
}
