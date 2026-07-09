using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 小屋场景（HouseScene）管理器
/// - 显示积分、动物数量
/// - 按钮：去森林 / 去高尔夫 / 打开商店
/// - 商店：花积分解锁装饰（简单 UI 列表）
/// </summary>
public class HouseManager : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text txtCoins;
    public TMP_Text txtAnimalCount;

    [Header("导航按钮")]
    public Button btnGoForest;
    public Button btnGoGolf;
    public Button btnOpenShop;

    [Header("商店面板（可选）")]
    public GameObject shopPanel;
    public Button     btnCloseShop;

    // ── 商店物品（在 Inspector 里配置）────────────────────────────
    [System.Serializable]
    public struct ShopItem
    {
        public string   itemId;
        public string   displayName;
        public int      cost;
        public Button   buyButton;
        public TMP_Text labelButton;  // 按钮文字：价格或"已拥有"
        public GameObject inSceneObj; // 解锁后激活的场景对象（如新窗户模型）
    }

    [Header("商店物品列表")]
    public ShopItem[] shopItems;

    // ── 生命周期 ─────────────────────────────────────────────────

    void Start()
    {
        if (btnGoForest)  btnGoForest.onClick.AddListener(SceneLoader.LoadForest);
        if (btnGoGolf)    btnGoGolf.onClick.AddListener(SceneLoader.LoadGolf);
        if (btnOpenShop)  btnOpenShop.onClick.AddListener(() => OpenShop(true));
        if (btnCloseShop) btnCloseShop.onClick.AddListener(() => OpenShop(false));

        if (shopPanel) shopPanel.SetActive(false);

        SetupShopButtons();
        RefreshHUD();
    }

    // ── UI 刷新 ──────────────────────────────────────────────────

    void RefreshHUD()
    {
        var data = SaveSystem.Instance?.Data;
        if (data == null) return;
        if (txtCoins)       txtCoins.text       = $"Coins: {data.coins}";
        if (txtAnimalCount) txtAnimalCount.text = $"Animals: {data.collectedAnimals.Count}";
    }

    // ── 商店 ─────────────────────────────────────────────────────

    void OpenShop(bool open)
    {
        if (shopPanel) shopPanel.SetActive(open);
        if (open) RefreshShop();
    }

    void SetupShopButtons()
    {
        for (int i = 0; i < shopItems.Length; i++)
        {
            int idx = i;
            if (shopItems[idx].buyButton != null)
                shopItems[idx].buyButton.onClick.AddListener(() => TryBuy(idx));
        }
        RefreshShop();
    }

    void RefreshShop()
    {
        foreach (var item in shopItems)
        {
            bool owned = SaveSystem.Instance?.IsUnlocked(item.itemId) ?? false;
            if (item.labelButton) item.labelButton.text = owned ? "Owned" : $"{item.cost} coins";
            if (item.buyButton)   item.buyButton.interactable = !owned;
            if (item.inSceneObj)  item.inSceneObj.SetActive(owned);
        }
        RefreshHUD();
    }

    void TryBuy(int idx)
    {
        var item = shopItems[idx];
        bool success = SaveSystem.Instance?.UnlockItem(item.itemId, item.cost) ?? false;
        if (success)
        {
            Debug.Log($"[House] Unlocked: {item.displayName}");
            RefreshShop();
        }
        else
        {
            Debug.Log($"[House] Cannot unlock {item.displayName} (owned or not enough coins)");
        }
    }
}
