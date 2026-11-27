using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EmojiOption
{
    public string id;
    public string symbol;
    public bool freeByDefault = true;
}

public class ChatEmojiManager : MonoBehaviour
{
    public static ChatEmojiManager Instance { get; private set; }

    [Header("Preset Quick Chat")]
    [SerializeField] private List<string> quickChatMessages = new List<string>
    {
        "Nice shot!",
        "Good luck!",
        "Close one!",
        "Well played!",
        "Rematch?"
    };

    [Header("Emojis")]
    [SerializeField] private List<EmojiOption> emojiOptions = new List<EmojiOption>
    {
        new EmojiOption { id = "emoji_wave", symbol = "👋", freeByDefault = true },
        new EmojiOption { id = "emoji_clap", symbol = "👏", freeByDefault = true },
        new EmojiOption { id = "emoji_fire", symbol = "🔥", freeByDefault = false },
        new EmojiOption { id = "emoji_crown", symbol = "👑", freeByDefault = false }
    };

    [Header("Anti-Spam")]
    [SerializeField] private float sendCooldownSeconds = 2.0f;
    private float lastSendTime = -999f;

    // Fired when local player sends a message or emoji: (isLocalPlayer, messageText)
    public event Action<bool, string> OnMessageDispatched;

    public IReadOnlyList<string> QuickChatMessages => quickChatMessages;
    public IReadOnlyList<EmojiOption> EmojiOptions => emojiOptions;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public bool CanSend()
    {
        return Time.unscaledTime - lastSendTime >= sendCooldownSeconds;
    }

    public bool SendQuickChat(int index)
    {
        if (!CanSend()) return false;
        if (index < 0 || index >= quickChatMessages.Count) return false;

        lastSendTime = Time.unscaledTime;
        string text = quickChatMessages[index];
        OnMessageDispatched?.Invoke(true, text);

        // Hook your multiplayer RPC / network message send here later using `text`
        return true;
    }

    public bool IsEmojiUnlocked(string emojiId)
    {
        EmojiOption option = emojiOptions.Find(e => e.id == emojiId);
        if (option == null) return false;

        if (ShopManager.Instance != null && ShopManager.Instance.IsUnlocked(emojiId))
        {
            return true;
        }

        return option.freeByDefault;
    }

    public bool SendEmoji(string emojiId)
    {
        if (!CanSend()) return false;
        if (!IsEmojiUnlocked(emojiId)) return false;

        EmojiOption option = emojiOptions.Find(e => e.id == emojiId);
        if (option == null) return false;

        lastSendTime = Time.unscaledTime;
        OnMessageDispatched?.Invoke(true, option.symbol);

        // Hook your multiplayer RPC / network emoji send here later using `option.symbol`
        return true;
    }

    // Call this when receiving a quick-chat or emoji from the opponent over the network
    public void ReceiveOpponentMessage(string text)
    {
        if (string.IsNullOrEmpty(text)) return;
        OnMessageDispatched?.Invoke(false, text);
    }
}
