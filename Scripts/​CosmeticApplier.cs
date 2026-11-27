using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StrikerVisual
{
    public string id;
    public Sprite strikerSprite;
    public GameObject strikerPrefab;
}

[Serializable]
public class BoardThemeVisual
{
    public string id;
    public Sprite boardSprite;
}

public class CosmeticApplier : MonoBehaviour
{
    public static CosmeticApplier Instance { get; private set; }

    [Header("Target Scene References")]
    [SerializeField] private SpriteRenderer boardRenderer;
    [SerializeField] private SpriteRenderer strikerRenderer;
    [SerializeField] private Transform strikerSpawnPoint;

    [Header("Cosmetic Visual Libraries")]
    [SerializeField] private List<StrikerVisual> strikerVisuals = new List<StrikerVisual>();
    [SerializeField] private List<BoardThemeVisual> boardThemeVisuals = new List<BoardThemeVisual>();

    private GameObject spawnedStrikerInstance;

    public event Action<string> OnStrikerApplied;
    public event Action<string> OnBoardThemeApplied;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ApplyEquippedCosmetics();
    }

    private void OnEnable()
    {
        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.OnShopUpdated += ApplyEquippedCosmetics;
        }
    }

    private void OnDisable()
    {
        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.OnShopUpdated -= ApplyEquippedCosmetics;
        }
    }

    public void ApplyEquippedCosmetics()
    {
        if (ShopManager.Instance == null) return;

        string equippedStrikerId = ShopManager.Instance.GetEquippedId(CosmeticCategory.Striker);
        string equippedBoardId = ShopManager.Instance.GetEquippedId(CosmeticCategory.BoardTheme);

        if (!string.IsNullOrEmpty(equippedStrikerId))
        {
            ApplyStriker(equippedStrikerId);
        }

        if (!string.IsNullOrEmpty(equippedBoardId))
        {
            ApplyBoardTheme(equippedBoardId);
        }
    }

    public void ApplyStriker(string strikerId)
    {
        StrikerVisual visual = strikerVisuals.Find(s => s.id == strikerId);
        if (visual == null) return;

        if (strikerRenderer != null && visual.strikerSprite != null)
        {
            strikerRenderer.sprite = visual.strikerSprite;
        }

        if (strikerSpawnPoint != null && visual.strikerPrefab != null)
        {
            if (spawnedStrikerInstance != null)
            {
                Destroy(spawnedStrikerInstance);
            }
            spawnedStrikerInstance = Instantiate(visual.strikerPrefab, strikerSpawnPoint.position, strikerSpawnPoint.rotation, strikerSpawnPoint);
        }

        OnStrikerApplied?.Invoke(strikerId);
    }

    public void ApplyBoardTheme(string boardId)
    {
        BoardThemeVisual visual = boardThemeVisuals.Find(b => b.id == boardId);
        if (visual == null) return;

        if (boardRenderer != null && visual.boardSprite != null)
        {
            boardRenderer.sprite = visual.boardSprite;
        }

        OnBoardThemeApplied?.Invoke(boardId);
    }
}
